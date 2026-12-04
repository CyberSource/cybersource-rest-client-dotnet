using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using CyberSource.Client;
using NUnit.Framework;

namespace cybersource_rest_client_netstandard.Test.Client
{
    /// <summary>
    /// Contract coverage for the cancellation plumbing: <see cref="ApiClient.CallApiAsync"/> and every
    /// generated <c>*Async</c> API method must accept an optional <see cref="CancellationToken"/> so callers
    /// can bound or abort an in-flight request. The token default keeps the change source-compatible.
    /// </summary>
    [TestFixture]
    public class CancellationTokenPlumbingTests
    {
        [Test]
        public void CallApiAsync_AcceptsOptionalCancellationToken()
        {
            MethodInfo method = typeof(ApiClient).GetMethod(nameof(ApiClient.CallApiAsync));
            Assert.That(method, Is.Not.Null);

            ParameterInfo token = method.GetParameters()
                .FirstOrDefault(p => p.ParameterType == typeof(CancellationToken));

            Assert.That(token, Is.Not.Null, "CallApiAsync must accept a CancellationToken.");
            Assert.That(token.HasDefaultValue, Is.True, "The CancellationToken must be optional (non-breaking).");
        }

        [Test]
        public void EveryGeneratedAsyncApiMethod_AcceptsOptionalCancellationToken()
        {
            // OAuthApi is hand-maintained (its async surface is commented out) and intentionally outside the sweep.
            var excludedTypes = new HashSet<string> { "OAuthApi", "ApiBase" };

            IEnumerable<Type> apiTypes = typeof(CyberSource.Api.CaptureApi).Assembly
                .GetTypes()
                .Where(t => t.IsClass
                            && !t.IsAbstract
                            && t.Namespace == "CyberSource.Api"
                            && t.Name.EndsWith("Api", StringComparison.Ordinal)
                            && !excludedTypes.Contains(t.Name));

            var offenders = new List<string>();

            foreach (Type apiType in apiTypes)
            {
                IEnumerable<MethodInfo> asyncMethods = apiType
                    .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                    .Where(m => m.Name.EndsWith("Async", StringComparison.Ordinal)
                                && typeof(Task).IsAssignableFrom(m.ReturnType));

                foreach (MethodInfo method in asyncMethods)
                {
                    ParameterInfo token = method.GetParameters()
                        .FirstOrDefault(p => p.ParameterType == typeof(CancellationToken));

                    if (token == null || !token.HasDefaultValue)
                    {
                        offenders.Add($"{apiType.Name}.{method.Name}");
                    }
                }
            }

            Assert.That(offenders, Is.Empty,
                "These generated async API methods do not accept an optional CancellationToken: "
                + string.Join(", ", offenders));
        }
    }
}
