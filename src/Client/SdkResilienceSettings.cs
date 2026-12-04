using System.Collections.Generic;

namespace CyberSource.Client
{
    /// <summary>
    /// Parsed, validated configuration for the SDK's client-side resilience controls (bulkhead and
    /// circuit breaker). Every control defaults to disabled, so existing behaviour is unchanged until a
    /// merchant opts in with a budget sized to its own thread/connection capacity.
    /// </summary>
    /// <remarks>
    /// Read from the merchant configuration dictionary using the keys below:
    /// <list type="bullet">
    ///   <item><c>maxConcurrentRequests</c> — bulkhead limit; 0 disables the bulkhead.</item>
    ///   <item><c>bulkheadAcquireTimeoutMs</c> — how long a caller waits for a slot before fast-failing; 0 = fail immediately.</item>
    ///   <item><c>circuitBreakerFailureThreshold</c> — consecutive transport failures that open the breaker; 0 disables it.</item>
    ///   <item><c>circuitBreakerDurationMs</c> — how long the breaker stays open before half-opening.</item>
    /// </list>
    /// </remarks>
    internal readonly struct SdkResilienceSettings
    {
        internal const string MaxConcurrentRequestsKey = "maxConcurrentRequests";
        internal const string BulkheadAcquireTimeoutKey = "bulkheadAcquireTimeoutMs";
        internal const string CircuitBreakerFailureThresholdKey = "circuitBreakerFailureThreshold";
        internal const string CircuitBreakerDurationKey = "circuitBreakerDurationMs";

        public int MaxConcurrentRequests { get; }
        public int BulkheadAcquireTimeoutMs { get; }
        public int CircuitBreakerFailureThreshold { get; }
        public int CircuitBreakerDurationMs { get; }

        public SdkResilienceSettings(
            int maxConcurrentRequests,
            int bulkheadAcquireTimeoutMs,
            int circuitBreakerFailureThreshold,
            int circuitBreakerDurationMs)
        {
            MaxConcurrentRequests = maxConcurrentRequests < 0 ? 0 : maxConcurrentRequests;
            BulkheadAcquireTimeoutMs = bulkheadAcquireTimeoutMs < 0 ? 0 : bulkheadAcquireTimeoutMs;
            CircuitBreakerFailureThreshold = circuitBreakerFailureThreshold < 0 ? 0 : circuitBreakerFailureThreshold;
            CircuitBreakerDurationMs = circuitBreakerDurationMs < 0 ? 0 : circuitBreakerDurationMs;
        }

        public bool BulkheadEnabled => MaxConcurrentRequests > 0;
        public bool CircuitBreakerEnabled => CircuitBreakerFailureThreshold > 0 && CircuitBreakerDurationMs > 0;
        public bool IsEnabled => BulkheadEnabled || CircuitBreakerEnabled;

        public static SdkResilienceSettings Disabled => new SdkResilienceSettings(0, 0, 0, 0);

        public static SdkResilienceSettings FromDictionary(IReadOnlyDictionary<string, string> config)
        {
            if (config == null) { return Disabled; }

            return new SdkResilienceSettings(
                Parse(config, MaxConcurrentRequestsKey),
                Parse(config, BulkheadAcquireTimeoutKey),
                Parse(config, CircuitBreakerFailureThresholdKey),
                Parse(config, CircuitBreakerDurationKey));
        }

        private static int Parse(IReadOnlyDictionary<string, string> config, string key)
        {
            return config.TryGetValue(key, out var value)
                ? SdkHttpMessageHandlerBuilder.ParseIntOrDefault(value, 0)
                : 0;
        }
    }
}
