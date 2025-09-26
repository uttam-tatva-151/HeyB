using BitwardenEnvCredManager.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitwardenEnvCredManager.Services
{
    public static class ManualTokenEntryHandler
    {
        public static void Handle(SecretManager manager)
        {
            Console.WriteLine(AppConstants.MANUAL_TOKEN_ENTRY_PROMPT);
            Console.WriteLine(AppConstants.MANUAL_TOKEN_OPTION_UAT);
            Console.WriteLine(AppConstants.MANUAL_TOKEN_OPTION_PROD);
            Console.WriteLine(AppConstants.MANUAL_TOKEN_OPTION_BOTH);
            Console.WriteLine(AppConstants.MANUAL_TOKEN_OPTION_ORGID);
            Console.Write(AppConstants.MANUAL_TOKEN_ENTER_CHOICE);
            string envChoice = Console.ReadLine()??string.Empty;
            envChoice = envChoice.Trim();

            switch (envChoice)
            {
                case "1":
                    UpdateToken(manager, AppConstants.UAT_ACCESS_TOKEN_ENV_KEY, AppConstants.UAT);
                    break;
                case "2":
                    UpdateToken(manager, AppConstants.PROD_ACCESS_TOKEN_ENV_KEY, AppConstants.PROD);
                    break;
                case "3":
                    UpdateToken(manager, AppConstants.UAT_ACCESS_TOKEN_ENV_KEY, AppConstants.UAT);
                    UpdateToken(manager, AppConstants.PROD_ACCESS_TOKEN_ENV_KEY, AppConstants.PROD);
                    break;
                case "4":
                    UpdateToken(manager, AppConstants.ORG_ID_ENV_KEY, AppConstants.ORGANIZATION);
                    break;
                default:
                    Console.WriteLine(AppConstants.MANUAL_TOKEN_INVALID_OPTION);
                    break;
            }
        }

        private static void UpdateToken(SecretManager manager, string envKey, string envName)
        {
            Console.Write($"Enter new {envName} token: ");
            string? newToken = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newToken))
            {
                manager.OnboardToken(envKey, newToken);
                Console.WriteLine($"\n==============================");
                Console.WriteLine($"{envName} token updated successfully.");
                Console.WriteLine("==============================");
            }
            else
            {
                Console.WriteLine(AppConstants.TOKEN_NOT_ENTERED_MESSAGE);
            }
        }
    }
}
