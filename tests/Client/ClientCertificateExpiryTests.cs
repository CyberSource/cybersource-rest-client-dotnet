using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using CyberSource.Client;
using Microsoft.Extensions.Logging;
using NUnit.Framework;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.Generators;
using Org.BouncyCastle.Crypto.Operators;
using Org.BouncyCastle.Math;
using Org.BouncyCastle.Pkcs;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.X509;

namespace cybersource_rest_client_netstandard.Test.Client
{
    [TestFixture]
    public class ClientCertificateExpiryTests
    {
        [Test]
        public void ExpiredClientCertificate_LogsError()
        {
            X509Certificate2 certificate = CreateCertificate(DateTime.Now.AddDays(-400), DateTime.Now.AddDays(-1));
            var logger = new CapturingLogger();

            ApiClient.ValidateClientCertificateExpiry(certificate, logger);

            Assert.That(logger.Records.Exists(record => record.Level == LogLevel.Error), Is.True);
            Assert.That(logger.Records.Exists(record => record.Level == LogLevel.Warning), Is.False);
        }

        [Test]
        public void ClientCertificateExpiringSoon_LogsWarning()
        {
            X509Certificate2 certificate = CreateCertificate(DateTime.Now.AddDays(-10), DateTime.Now.AddDays(30));
            var logger = new CapturingLogger();

            ApiClient.ValidateClientCertificateExpiry(certificate, logger);

            Assert.That(logger.Records.Exists(record => record.Level == LogLevel.Warning), Is.True);
            Assert.That(logger.Records.Exists(record => record.Level == LogLevel.Error), Is.False);
        }

        [Test]
        public void GetHttpTransportOptions_ExpiredClientCertificate_LogsErrorAndKeepsCertificate()
        {
            string directory = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            string certificatePath = Path.Combine(directory, "expired-client.p12");
            const string certificatePassword = "test-password";
            File.WriteAllBytes(certificatePath, CreatePkcs12Certificate(
                DateTime.Now.AddDays(-400),
                DateTime.Now.AddDays(-1),
                certificatePassword));

            var logger = new CapturingLogger();
            var loggerFactory = new CapturingLoggerFactory(logger);
            ILogger previousCacheLogger = AuthenticationSdk.util.Cache.Logger;

            try
            {
                var configValues = new Dictionary<string, string>
                {
                    { "authenticationType", "JWT" },
                    { "merchantID", "test_merchant" },
                    { "runEnvironment", "apitest.cybersource.com" },
                    { "jwtKeyType", "SHARED_SECRET" },
                    { "merchantKeyId", "test_key_id" },
                    { "merchantsecretKey", "cnVuX2Vudmlyb25tZW50X3NoYXJlZF9zZWNyZXQ=" },
                    { "enableClientCert", "true" },
                    { "clientCertDirectory", directory },
                    { "clientCertFile", Path.GetFileName(certificatePath) },
                    { "clientCertPassword", certificatePassword }
                };
                var config = new Configuration(merchConfigDictObj: configValues, loggerFactory: loggerFactory);
                var apiClient = new ApiClient(config);
                MethodInfo getTransportOptions = typeof(ApiClient).GetMethod(
                    "GetHttpTransportOptions",
                    BindingFlags.Instance | BindingFlags.NonPublic);

                Assert.That(getTransportOptions, Is.Not.Null);
                var transportOptions = (HttpTransportOptions)getTransportOptions.Invoke(
                    apiClient,
                    new object[]
                    {
                        config.MerchantNetworkSettings,
                        config.MerchantCredentialSettings,
                        null,
                        TimeSpan.FromSeconds(30)
                    });

                Assert.That(logger.Records.Exists(record => record.Level == LogLevel.Error), Is.True);
                Assert.That(transportOptions.ClientCertificates, Has.Count.EqualTo(1));
            }
            finally
            {
                AuthenticationSdk.util.Cache.Logger = previousCacheLogger;
                Directory.Delete(directory, true);
            }
        }

        private static X509Certificate2 CreateCertificate(DateTime notBefore, DateTime notAfter)
        {
            var random = new SecureRandom();
            var keyPairGenerator = new RsaKeyPairGenerator();
            keyPairGenerator.Init(new KeyGenerationParameters(random, 2048));
            AsymmetricCipherKeyPair keyPair = keyPairGenerator.GenerateKeyPair();

            var certificateGenerator = new X509V3CertificateGenerator();
            certificateGenerator.SetSerialNumber(BigInteger.ValueOf(Math.Abs(Guid.NewGuid().GetHashCode()) + 1));
            var name = new X509Name("CN=client-certificate-expiry-test");
            certificateGenerator.SetIssuerDN(name);
            certificateGenerator.SetSubjectDN(name);
            certificateGenerator.SetNotBefore(notBefore.ToUniversalTime());
            certificateGenerator.SetNotAfter(notAfter.ToUniversalTime());
            certificateGenerator.SetPublicKey(keyPair.Public);

            var signatureFactory = new Asn1SignatureFactory("SHA256WithRSA", keyPair.Private, random);
            Org.BouncyCastle.X509.X509Certificate certificate = certificateGenerator.Generate(signatureFactory);
            return new X509Certificate2(certificate.GetEncoded());
        }

        private static byte[] CreatePkcs12Certificate(DateTime notBefore, DateTime notAfter, string password)
        {
            var random = new SecureRandom();
            var keyPairGenerator = new RsaKeyPairGenerator();
            keyPairGenerator.Init(new KeyGenerationParameters(random, 2048));
            AsymmetricCipherKeyPair keyPair = keyPairGenerator.GenerateKeyPair();

            var certificateGenerator = new X509V3CertificateGenerator();
            certificateGenerator.SetSerialNumber(BigInteger.ValueOf(Math.Abs(Guid.NewGuid().GetHashCode()) + 1));
            var name = new X509Name("CN=client-certificate-expiry-test");
            certificateGenerator.SetIssuerDN(name);
            certificateGenerator.SetSubjectDN(name);
            certificateGenerator.SetNotBefore(notBefore.ToUniversalTime());
            certificateGenerator.SetNotAfter(notAfter.ToUniversalTime());
            certificateGenerator.SetPublicKey(keyPair.Public);

            var signatureFactory = new Asn1SignatureFactory("SHA256WithRSA", keyPair.Private, random);
            Org.BouncyCastle.X509.X509Certificate certificate = certificateGenerator.Generate(signatureFactory);
            var store = new Pkcs12StoreBuilder().Build();
            store.SetKeyEntry(
                "client-certificate",
                new AsymmetricKeyEntry(keyPair.Private),
                new[] { new X509CertificateEntry(certificate) });

            using (var stream = new MemoryStream())
            {
                store.Save(stream, password.ToCharArray(), random);
                return stream.ToArray();
            }
        }

        private sealed class CapturingLogger : ILogger<ApiClient>
        {
            public List<LogRecord> Records { get; } = new List<LogRecord>();

            public IDisposable BeginScope<TState>(TState state) where TState : notnull => NullScope.Instance;

            public bool IsEnabled(LogLevel logLevel) => true;

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                Records.Add(new LogRecord(logLevel, formatter(state, exception)));
            }
        }

        private sealed class CapturingLoggerFactory : ILoggerFactory
        {
            private readonly ILogger _logger;

            public CapturingLoggerFactory(ILogger logger)
            {
                _logger = logger;
            }

            public ILogger CreateLogger(string categoryName) => _logger;

            public void AddProvider(ILoggerProvider provider) { }

            public void Dispose() { }
        }

        private sealed class LogRecord
        {
            public LogRecord(LogLevel level, string message)
            {
                Level = level;
                Message = message;
            }

            public LogLevel Level { get; }
            public string Message { get; }
        }

        private sealed class NullScope : IDisposable
        {
            public static readonly NullScope Instance = new NullScope();
            public void Dispose() { }
        }
    }
}