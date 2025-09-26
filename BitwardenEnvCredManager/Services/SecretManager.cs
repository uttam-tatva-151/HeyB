using System;
using BitwardenEnvCredManager.Constants;
using BitwardenEnvCredManager.Utils;

namespace BitwardenEnvCredManager.Services
{
    public class SecretManager(string encryptionKey)
    {
        private readonly string _encryptionKey = encryptionKey;

        // Onboard all default tokens (UAT, PROD, ORG_ID)
        public void OnboardToken()
        {
            try
            {
                SetEncryptedEnv(AppConstants.UAT_ACCESS_TOKEN_ENV_KEY, CredentialConstants.UAT_BITWARDEN_AUTH_TOKEN, AppConstants.UAT);
                SetEncryptedEnv(AppConstants.PROD_ACCESS_TOKEN_ENV_KEY, CredentialConstants.PROD_BITWARDEN_AUTH_TOKEN, AppConstants.PROD);
                SetEncryptedEnv(AppConstants.ORG_ID_ENV_KEY, CredentialConstants.ORGANIZATION_ID, AppConstants.ORGANIZATION);

                Console.WriteLine(AppConstants.DEFAULT_CREDENTIALS_ONBOARDED_MESSAGE);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to onboard tokens: {ex.Message}");
            }
        }

        // Onboard a specific token manually
        public void OnboardToken(string envKey, string tokenValue)
        {
            try
            {
                SetEncryptedEnv(envKey, tokenValue, envKey);
                Console.WriteLine($"Token onboarded to ENV '{envKey}' successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to onboard token for {envKey}: {ex.Message}");
            }
        }

        // Remove all tokens (UAT, PROD, ORG_ID)
        public void OffboardToken()
        {
            ClearEnv(AppConstants.UAT_ACCESS_TOKEN_ENV_KEY, AppConstants.UAT);
            ClearEnv(AppConstants.PROD_ACCESS_TOKEN_ENV_KEY, AppConstants.PROD);
            ClearEnv(AppConstants.ORG_ID_ENV_KEY, AppConstants.ORGANIZATION);

            Console.WriteLine(AppConstants.CREDENTIALS_OFFBOARDED_MESSAGE);
        }

        // Show the status of all tokens
        public void ShowEnvToken()
        {
            ShowTokenStatus(AppConstants.UAT_ACCESS_TOKEN_ENV_KEY, AppConstants.UAT);
            ShowTokenStatus(AppConstants.PROD_ACCESS_TOKEN_ENV_KEY, AppConstants.PROD);
            ShowTokenStatus(AppConstants.ORG_ID_ENV_KEY, AppConstants.ORGANIZATION);
        }

    
        private void SetEncryptedEnv(string envKey, string plainValue, string label)
        {
            string encrypted = CryptoHelper.Encrypt(plainValue, _encryptionKey);
            Environment.SetEnvironmentVariable(envKey, encrypted, EnvironmentVariableTarget.User);
            Console.WriteLine($"[+] {label} token set in ENV '{envKey}'.");
        }

        private static void ClearEnv(string envKey, string label)
        {
            Environment.SetEnvironmentVariable(envKey, null, EnvironmentVariableTarget.User);
            Console.WriteLine($"[-] {label} token removed from ENV '{envKey}'.");
        }

        private static void ShowTokenStatus(string envKey, string label)
        {
            string? token = Environment.GetEnvironmentVariable(envKey, EnvironmentVariableTarget.User);

            if (string.IsNullOrEmpty(token))
            {
                Console.WriteLine($"[!] {label} token not found in ENV '{envKey}'.");
                return;
            }
            else
            {
                Console.WriteLine($"[✓] {label} token is present and active in environment");
            }
        }
    }
}
