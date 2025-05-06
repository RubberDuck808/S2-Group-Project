using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class RsaKeyGenerator
    {
        private RSA _rsa;

        public RsaKeyGenerator(int keySize = 2048)
        {
            _rsa = RSA.Create(keySize);
        }

        public string GetPrivateKeyPem()
        {
            var privateKeyBytes = _rsa.ExportPkcs8PrivateKey();
            return PemEncode("PRIVATE KEY", privateKeyBytes);
        }

        public string GetPublicKeyPem()
        {
            var publicKeyBytes = _rsa.ExportSubjectPublicKeyInfo();
            return PemEncode("PUBLIC KEY", publicKeyBytes);
        }

        public string GetPublicKeyBase64()
        {
            var publicKeyBytes = _rsa.ExportSubjectPublicKeyInfo();
            return Convert.ToBase64String(publicKeyBytes);
        }

        public string GetPrivateKeyBase64()
        {
            var privateKeyBytes = _rsa.ExportPkcs8PrivateKey();
            return Convert.ToBase64String(privateKeyBytes);
        }

        private string PemEncode(string label, byte[] data)
        {
            var builder = new StringBuilder();
            builder.AppendLine($"-----BEGIN {label}-----");
            builder.AppendLine(Convert.ToBase64String(data, Base64FormattingOptions.InsertLineBreaks));
            builder.AppendLine($"-----END {label}-----");
            return builder.ToString();
        }
    }
}
