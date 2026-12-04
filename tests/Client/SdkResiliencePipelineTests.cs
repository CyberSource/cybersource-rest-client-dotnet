using System;
using System.Diagnostics;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using CyberSource.Client;
using NUnit.Framework;

namespace cybersource_rest_client_netstandard.Test.Client
{
    /// <summary>
    /// Fault-injection coverage for <see cref="SdkResiliencePipeline"/>. Each test drives a real
    /// <see cref="SemaphoreSlim"/>-backed bulkhead and the real circuit-breaker state with injected slow /
    /// hung / failing sends (no mocking of the controls themselves), proving the caller stays responsive
    /// and that saturation / sustained failure fail fast instead of pinning threads.
    /// </summary>
    [TestFixture]
    public class SdkResiliencePipelineTests
    {
        private static Func<CancellationToken, Task<HttpResponseMessage>> Hung(Task gate) =>
            async ct =>
            {
                await gate.ConfigureAwait(false);
                return new HttpResponseMessage();
            };

        [Test]
        public async Task Disabled_RunsActionDirectly()
        {
            var client = new HttpClient();
            var expected = new HttpResponseMessage();

            var result = await SdkResiliencePipeline.ExecuteAsync(
                client, SdkResilienceSettings.Disabled, _ => Task.FromResult(expected), CancellationToken.None);

            Assert.That(result, Is.SameAs(expected));
        }

        [Test]
        public async Task Bulkhead_RejectsAndStaysResponsive_WhenDependencyIsHung()
        {
            var client = new HttpClient();
            var settings = new SdkResilienceSettings(
                maxConcurrentRequests: 2, bulkheadAcquireTimeoutMs: 0,
                circuitBreakerFailureThreshold: 0, circuitBreakerDurationMs: 0);

            var gate = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);

            // Fill both slots with hung sends that never complete until the gate is released.
            var t1 = SdkResiliencePipeline.ExecuteAsync(client, settings, Hung(gate.Task), CancellationToken.None);
            var t2 = SdkResiliencePipeline.ExecuteAsync(client, settings, Hung(gate.Task), CancellationToken.None);
            await Task.Delay(100); // let both acquire their slots

            // A third caller must fail fast rather than block behind the hung dependency.
            var stopwatch = Stopwatch.StartNew();
            Assert.ThrowsAsync<SdkBulkheadRejectedException>(async () =>
                await SdkResiliencePipeline.ExecuteAsync(client, settings, Hung(gate.Task), CancellationToken.None));
            stopwatch.Stop();
            Assert.That(stopwatch.ElapsedMilliseconds, Is.LessThan(2000), "Bulkhead rejection must be fast.");

            gate.SetResult(true);
            await Task.WhenAll(t1, t2);

            // Slots are freed again after the hung calls drain.
            var after = await SdkResiliencePipeline.ExecuteAsync(
                client, settings, _ => Task.FromResult(new HttpResponseMessage()), CancellationToken.None);
            Assert.That(after, Is.Not.Null);
        }

        [Test]
        public void CircuitBreaker_OpensAfterThreshold_ThenFailsFastWithoutInvoking()
        {
            var client = new HttpClient();
            var settings = new SdkResilienceSettings(
                maxConcurrentRequests: 0, bulkheadAcquireTimeoutMs: 0,
                circuitBreakerFailureThreshold: 3, circuitBreakerDurationMs: 10000);

            int invocations = 0;
            Func<CancellationToken, Task<HttpResponseMessage>> failing = _ =>
            {
                invocations++;
                throw new HttpRequestException("injected transport failure");
            };

            for (int i = 0; i < 3; i++)
            {
                Assert.ThrowsAsync<HttpRequestException>(async () =>
                    await SdkResiliencePipeline.ExecuteAsync(client, settings, failing, CancellationToken.None));
            }

            // Breaker is now open: the next call must fail fast without ever invoking the action.
            Assert.ThrowsAsync<SdkCircuitOpenException>(async () =>
                await SdkResiliencePipeline.ExecuteAsync(client, settings, failing, CancellationToken.None));
            Assert.That(invocations, Is.EqualTo(3));
        }

        [Test]
        public async Task CircuitBreaker_SuccessResetsConsecutiveFailures()
        {
            var client = new HttpClient();
            var settings = new SdkResilienceSettings(
                maxConcurrentRequests: 0, bulkheadAcquireTimeoutMs: 0,
                circuitBreakerFailureThreshold: 3, circuitBreakerDurationMs: 10000);

            Func<CancellationToken, Task<HttpResponseMessage>> failing = _ =>
                throw new HttpRequestException("injected transport failure");

            // Two failures, then a success resets the counter, so the breaker stays closed.
            for (int i = 0; i < 2; i++)
            {
                Assert.ThrowsAsync<HttpRequestException>(async () =>
                    await SdkResiliencePipeline.ExecuteAsync(client, settings, failing, CancellationToken.None));
            }

            await SdkResiliencePipeline.ExecuteAsync(
                client, settings, _ => Task.FromResult(new HttpResponseMessage()), CancellationToken.None);

            // A further failure is only the first since reset, so the breaker is still closed.
            Assert.ThrowsAsync<HttpRequestException>(async () =>
                await SdkResiliencePipeline.ExecuteAsync(client, settings, failing, CancellationToken.None));
        }

        [Test]
        public void CallerCancellation_DoesNotTripBreaker()
        {
            var client = new HttpClient();
            var settings = new SdkResilienceSettings(
                maxConcurrentRequests: 0, bulkheadAcquireTimeoutMs: 0,
                circuitBreakerFailureThreshold: 1, circuitBreakerDurationMs: 10000);

            using var cts = new CancellationTokenSource();
            cts.Cancel();

            Func<CancellationToken, Task<HttpResponseMessage>> canceled = ct =>
            {
                ct.ThrowIfCancellationRequested();
                return Task.FromResult(new HttpResponseMessage());
            };

            Assert.ThrowsAsync<OperationCanceledException>(async () =>
                await SdkResiliencePipeline.ExecuteAsync(client, settings, canceled, cts.Token));

            // Breaker must remain closed (cancellation is not a dependency failure): a normal send succeeds.
            Assert.DoesNotThrowAsync(async () =>
                await SdkResiliencePipeline.ExecuteAsync(
                    client, settings, _ => Task.FromResult(new HttpResponseMessage()), CancellationToken.None));
        }
    }
}
