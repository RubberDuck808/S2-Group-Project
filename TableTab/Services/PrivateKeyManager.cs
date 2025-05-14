using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.Security.KeyVault.Secrets;

namespace Services
{
    public class PrivateKeyManager
    {
        string keyVaultUri = "https://tabletap.vault.azure.net/";
        public void SetKey(string name,string value)
        {
            var client = new SecretClient(new Uri(keyVaultUri), new DefaultAzureCredential());

            // Store the secret in Azure Key Vault
            KeyVaultSecret secret = new KeyVaultSecret(name, value);

            // Set the secret in the Key Vault
            client.SetSecret(secret);

            Console.WriteLine($"Secret '{name}' has been stored in Key Vault.");
        }
        public string GetKey(string name) 
        {
            var client = new SecretClient(new Uri(keyVaultUri), new DefaultAzureCredential());

            try
            {
                // Retrieve the secret from Azure Key Vault
                KeyVaultSecret retrievedSecret = client.GetSecret(name);

                // Access the secret value
                string secretValue = retrievedSecret.Value;

                Console.WriteLine($"Secret '{name}' retrieved from Key Vault: {secretValue}");
                return secretValue;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred while retrieving the secret: {ex.Message}");
                return null;
            }
        }
    }
}
