using System.Collections.Generic;
using CyberSource.Client;
using NUnit.Framework;

namespace cybersource_rest_client_netstandard.Test.Client
{
    /// <summary>
    /// Coverage for <see cref="SdkResilienceSettings"/> parsing: every control defaults to disabled, keys are
    /// read from the merchant config dictionary, invalid / negative values are treated as disabled, and the
    /// enabled flags require the right combination of values.
    /// </summary>
    [TestFixture]
    public class SdkResilienceSettingsTests
    {
        [Test]
        public void NullDictionary_IsDisabled()
        {
            var settings = SdkResilienceSettings.FromDictionary(null);

            Assert.That(settings.IsEnabled, Is.False);
            Assert.That(settings.BulkheadEnabled, Is.False);
            Assert.That(settings.CircuitBreakerEnabled, Is.False);
        }

        [Test]
        public void EmptyDictionary_IsDisabled()
        {
            var settings = SdkResilienceSettings.FromDictionary(new Dictionary<string, string>());

            Assert.That(settings.IsEnabled, Is.False);
            Assert.That(settings.MaxConcurrentRequests, Is.EqualTo(0));
            Assert.That(settings.CircuitBreakerFailureThreshold, Is.EqualTo(0));
        }

        [Test]
        public void ParsesConfiguredValues()
        {
            var config = new Dictionary<string, string>
            {
                [SdkResilienceSettings.MaxConcurrentRequestsKey] = "100",
                [SdkResilienceSettings.BulkheadAcquireTimeoutKey] = "250",
                [SdkResilienceSettings.CircuitBreakerFailureThresholdKey] = "5",
                [SdkResilienceSettings.CircuitBreakerDurationKey] = "30000",
            };

            var settings = SdkResilienceSettings.FromDictionary(config);

            Assert.That(settings.MaxConcurrentRequests, Is.EqualTo(100));
            Assert.That(settings.BulkheadAcquireTimeoutMs, Is.EqualTo(250));
            Assert.That(settings.CircuitBreakerFailureThreshold, Is.EqualTo(5));
            Assert.That(settings.CircuitBreakerDurationMs, Is.EqualTo(30000));
            Assert.That(settings.BulkheadEnabled, Is.True);
            Assert.That(settings.CircuitBreakerEnabled, Is.True);
            Assert.That(settings.IsEnabled, Is.True);
        }

        [Test]
        public void BulkheadEnabled_RequiresPositiveLimit()
        {
            var config = new Dictionary<string, string>
            {
                [SdkResilienceSettings.MaxConcurrentRequestsKey] = "0",
            };

            Assert.That(SdkResilienceSettings.FromDictionary(config).BulkheadEnabled, Is.False);
        }

        [Test]
        public void CircuitBreaker_RequiresBothThresholdAndDuration()
        {
            var thresholdOnly = new Dictionary<string, string>
            {
                [SdkResilienceSettings.CircuitBreakerFailureThresholdKey] = "5",
            };
            var durationOnly = new Dictionary<string, string>
            {
                [SdkResilienceSettings.CircuitBreakerDurationKey] = "30000",
            };

            Assert.That(SdkResilienceSettings.FromDictionary(thresholdOnly).CircuitBreakerEnabled, Is.False);
            Assert.That(SdkResilienceSettings.FromDictionary(durationOnly).CircuitBreakerEnabled, Is.False);
        }

        [Test]
        public void NonNumericAndNegativeValues_AreTreatedAsDisabled()
        {
            var config = new Dictionary<string, string>
            {
                [SdkResilienceSettings.MaxConcurrentRequestsKey] = "not-a-number",
                [SdkResilienceSettings.BulkheadAcquireTimeoutKey] = "-5",
                [SdkResilienceSettings.CircuitBreakerFailureThresholdKey] = "-1",
                [SdkResilienceSettings.CircuitBreakerDurationKey] = "abc",
            };

            var settings = SdkResilienceSettings.FromDictionary(config);

            Assert.That(settings.MaxConcurrentRequests, Is.EqualTo(0));
            Assert.That(settings.BulkheadAcquireTimeoutMs, Is.EqualTo(0));
            Assert.That(settings.CircuitBreakerFailureThreshold, Is.EqualTo(0));
            Assert.That(settings.CircuitBreakerDurationMs, Is.EqualTo(0));
            Assert.That(settings.IsEnabled, Is.False);
        }
    }
}
