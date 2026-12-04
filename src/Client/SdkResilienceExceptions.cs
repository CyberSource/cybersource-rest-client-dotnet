using System;

namespace CyberSource.Client
{
    /// <summary>
    /// Base type for fast-fail rejections raised by the SDK's client-side resilience controls
    /// (bulkhead and circuit breaker) before a request is sent to CyberSource.
    /// </summary>
    public class SdkResilienceException : Exception
    {
        public SdkResilienceException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when the SDK-owned bulkhead is saturated: in-flight requests have reached the configured
    /// <c>maxConcurrentRequests</c> limit and no slot became free within the acquire budget. Failing fast
    /// here bounds how many caller threads a slow dependency can consume.
    /// </summary>
    public sealed class SdkBulkheadRejectedException : SdkResilienceException
    {
        /// <summary>The configured concurrency limit that was reached.</summary>
        public int MaxConcurrentRequests { get; }

        public SdkBulkheadRejectedException(int maxConcurrentRequests)
            : base($"Request rejected by the SDK bulkhead: the maxConcurrentRequests limit of {maxConcurrentRequests} in-flight requests was reached.")
        {
            MaxConcurrentRequests = maxConcurrentRequests;
        }
    }

    /// <summary>
    /// Thrown while the SDK circuit breaker is open after sustained failures. The request is not sent;
    /// the breaker half-opens automatically once the configured <c>circuitBreakerDurationMs</c> elapses.
    /// </summary>
    public sealed class SdkCircuitOpenException : SdkResilienceException
    {
        /// <summary>UTC instant until which the breaker stays open and rejects requests.</summary>
        public DateTime OpenUntilUtc { get; }

        public SdkCircuitOpenException(DateTime openUntilUtc)
            : base($"Request rejected: the SDK circuit breaker is open until {openUntilUtc:O} after sustained failures.")
        {
            OpenUntilUtc = openUntilUtc;
        }
    }
}
