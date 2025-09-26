using BitwardenEnvCredManager.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BitwardenEnvCredManager.Services
{
    public static class MenuManager
    {
        public static void RunMenu(SecretManager manager)
        {
            while (true)
            {
                PrintMenu();
                string? input = Console.ReadLine()??string.Empty;
                input = input.Trim();
                HandleMenuChoice(input, manager);
            }
        }

        private static void PrintMenu()
        {
            Console.WriteLine(AppConstants.SECRETMANAGER_MENU_TITLE);
            Console.WriteLine(AppConstants.ONBOARD_CREDENTIALS);
            Console.WriteLine(AppConstants.OFFBOARD_CREDENTIALS);
            Console.WriteLine(AppConstants.VALIDATE_STATUS);
            Console.WriteLine(AppConstants.MANAGE_CREDENTIALS);
            Console.WriteLine(AppConstants.EXIT_APPLICATION);
            Console.Write(AppConstants.MENU_PROMPT);
        }

        private static void HandleMenuChoice(string? choice, SecretManager manager)
        {
            switch (choice)
            {
                case "1":
                    manager.OnboardToken();
                    break;

                case "2":
                    manager.OffboardToken();
                    break;

                case "3":
                    manager.ShowEnvToken();
                    break;

                case "4":
                    ManualTokenEntryHandler.Handle(manager);
                    break;

                case "5":
                    Console.WriteLine(AppConstants.EXITED);
                    Environment.Exit(0);
                    break;

                default:
                    Console.WriteLine(AppConstants.INVALID_OPTION_SELECTED);
                    break;
            }
        }
    }
}
