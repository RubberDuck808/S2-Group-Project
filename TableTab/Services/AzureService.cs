using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    internal class AzureService
    {
        private readonly SecretClient _client;

        public AzureService(string keyVaultUri)
        {
            _client = new SecretClient(new Uri(keyVaultUri), new DefaultAzureCredential());
        }

        public void SaveKey(string name, string value)
        {
            _client.SetSecret(name, value);
            Console.WriteLine($"✅ Saved secret '{name}' to Azure Key Vault.");
        }

        public string GetKey(string name)
        {
            try
            {
                KeyVaultSecret secret = _client.GetSecret(name);
                return secret.Value;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Failed to retrieve secret: {ex.Message}");
                return null;
            }
        }
    }
}
