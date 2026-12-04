using System;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace CyberSource.Client
{
    /// <summary>
    /// Applies the SDK's client-side resilience controls around a single outbound HTTP send:
    /// a bounded-concurrency <b>bulkhead</b> that fast-fails when saturated, and a <b>circuit breaker</b>
    /// that trips after sustained transport failures and fails fast while open.
    /// </summary>
    /// <remarks>
    /// State is keyed per <see cref="HttpClient"/> via a <see cref="ConditionalWeakTable{TKey,TValue}"/>, so each
    /// SDK-owned (cached) client gets its own bulkhead/breaker and the state is collected when the client is evicted.
    /// When no control is enabled the action runs directly with no added allocation or locking.
    /// </remarks>
    internal static class SdkResiliencePipeline
    {
        private sealed class State
        {
            public SemaphoreSlim Gate;
            public int ConsecutiveFailures;
            public long OpenUntilTicksUtc;
            public readonly object Sync = new object();
        }

        private static readonly ConditionalWeakTable<HttpClient, State> States =
            new ConditionalWeakTable<HttpClient, State>();

        internal static async Task<HttpResponseMessage> ExecuteAsync(
            HttpClient client,
            SdkResilienceSettings settings,
            Func<CancellationToken, Task<HttpResponseMessage>> action,
            CancellationToken cancellationToken)
        {
            if (client == null) { throw new ArgumentNullException(nameof(client)); }
            if (action == null) { throw new ArgumentNullException(nameof(action)); }

            if (!settings.IsEnabled)
            {
                return await action(cancellationToken).ConfigureAwait(false);
            }

            State state = States.GetValue(client, _ => CreateState(settings));

            if (settings.CircuitBreakerEnabled)
            {
                lock (state.Sync)
                {
                    if (state.OpenUntilTicksUtc > DateTime.UtcNow.Ticks)
                    {
                        throw new SdkCircuitOpenException(new DateTime(state.OpenUntilTicksUtc, DateTimeKind.Utc));
                    }
                }
            }

            bool acquired = false;
            if (settings.BulkheadEnabled)
            {
                acquired = await state.Gate.WaitAsync(settings.BulkheadAcquireTimeoutMs, cancellationToken).ConfigureAwait(false);
                if (!acquired)
                {
                    throw new SdkBulkheadRejectedException(settings.MaxConcurrentRequests);
                }
            }

            try
            {
                HttpResponseMessage response = await action(cancellationToken).ConfigureAwait(false);
                RecordSuccess(state, settings);
                return response;
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                // Caller-initiated cancellation is not a dependency failure, so it must not trip the breaker.
                throw;
            }
            catch (Exception)
            {
                RecordFailure(state, settings);
                throw;
            }
            finally
            {
                if (acquired) { state.Gate.Release(); }
            }
        }

        private static State CreateState(SdkResilienceSettings settings)
        {
            return new State
            {
                Gate = settings.BulkheadEnabled
                    ? new SemaphoreSlim(settings.MaxConcurrentRequests, settings.MaxConcurrentRequests)
                    : null
            };
        }

        private static void RecordSuccess(State state, SdkResilienceSettings settings)
        {
            if (!settings.CircuitBreakerEnabled) { return; }
            lock (state.Sync) { state.ConsecutiveFailures = 0; }
        }

        private static void RecordFailure(State state, SdkResilienceSettings settings)
        {
            if (!settings.CircuitBreakerEnabled) { return; }
            lock (state.Sync)
            {
                state.ConsecutiveFailures++;
                if (state.ConsecutiveFailures >= settings.CircuitBreakerFailureThreshold)
                {
                    state.OpenUntilTicksUtc = DateTime.UtcNow.AddMilliseconds(settings.CircuitBreakerDurationMs).Ticks;
                    state.ConsecutiveFailures = 0;
                }
            }
        }
    }
}
