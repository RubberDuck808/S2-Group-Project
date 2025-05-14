using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class RsaEncryptionService
    {
        private readonly string _keyVaultUri;
        private readonly AzureService _vault;

        public RsaEncryptionService(string keyVaultUri)
        {
            _keyVaultUri = keyVaultUri;
            _vault = new AzureService(keyVaultUri);
        }

        public string EncryptData(string plainText, string publicKeyName)
        {
            string pem = _vault.GetKey(publicKeyName);
            using RSA rsa = RSA.Create();
            rsa.ImportFromPem(pem.ToCharArray());

            byte[] bytesToEncrypt = Encoding.UTF8.GetBytes(plainText);
            byte[] encryptedBytes = rsa.Encrypt(bytesToEncrypt, RSAEncryptionPadding.Pkcs1);
            return Convert.ToBase64String(encryptedBytes);
        }

        public string DecryptData(string cipherText, string privateKeyName)
        {
            string pem = _vault.GetKey(privateKeyName);
            using RSA rsa = RSA.Create();
            rsa.ImportFromPem(pem.ToCharArray());

            byte[] bytesToDecrypt = Convert.FromBase64String(cipherText);
            byte[] decryptedBytes = rsa.Decrypt(bytesToDecrypt, RSAEncryptionPadding.Pkcs1);
            return Encoding.UTF8.GetString(decryptedBytes);
        }
    }
}
