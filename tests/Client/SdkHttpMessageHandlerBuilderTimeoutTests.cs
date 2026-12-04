using System;
using System.Linq;
using System.Net.Http;
using CyberSource.Client;
using NUnit.Framework;

namespace cybersource_rest_client_netstandard.Test.Client
{
    /// <summary>
    /// Coverage for the finite-timeout invariant on the SDK-owned transport: a null, zero, or negative
    /// timeout must never resolve to an infinite wait, and a caller-supplied positive timeout is honored.
    /// Also pins the shipped <see cref="Configuration"/> default to the payment-sized value.
    /// </summary>
    [TestFixture]
    public class SdkHttpMessageHandlerBuilderTimeoutTests
    {
        private static readonly TimeSpan ExpectedDefault = TimeSpan.FromMilliseconds(12000);

        private static HttpClient Build(TimeSpan? timeout)
        {
            var options = new HttpTransportOptions { Timeout = timeout };
            return SdkHttpMessageHandlerBuilder.Build(
                options,
                maxConnectionsPerServer: 100,
                pooledConnectionIdleTimeoutMs: 60000,
                pooledConnectionLifetimeMinutes: 5);
        }

        [Test]
        public void NullTimeout_FallsBackToFiniteDefault_NotInfinite()
        {
            using var client = Build(null);

            Assert.That(client.Timeout, Is.EqualTo(ExpectedDefault));
            Assert.That(client.Timeout, Is.Not.EqualTo(System.Threading.Timeout.InfiniteTimeSpan));
        }

        [Test]
        public void ZeroTimeout_IsRejected_AndReplacedWithDefault()
        {
            using var client = Build(TimeSpan.Zero);

            Assert.That(client.Timeout, Is.EqualTo(ExpectedDefault));
        }

        [Test]
        public void NegativeTimeout_IsRejected_AndReplacedWithDefault()
        {
            using var client = Build(TimeSpan.FromMilliseconds(-1));

            Assert.That(client.Timeout, Is.EqualTo(ExpectedDefault));
        }

        [Test]
        public void PositiveTimeout_IsHonored()
        {
            var caller = TimeSpan.FromSeconds(8);

            using var client = Build(caller);

            Assert.That(client.Timeout, Is.EqualTo(caller));
        }

        [Test]
        public void Configuration_DefaultTimeout_IsPaymentSized()
        {
            var timeoutParam = typeof(Configuration)
                .GetConstructors()
                .SelectMany(c => c.GetParameters())
                .First(p => p.Name == "timeout");

            Assert.That(timeoutParam.HasDefaultValue, Is.True);
            Assert.That(timeoutParam.DefaultValue, Is.EqualTo(12000));
        }
    }
}
