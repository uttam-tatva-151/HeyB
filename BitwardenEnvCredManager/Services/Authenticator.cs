using BitwardenEnvCredManager.Constants;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;


namespace BitwardenEnvCredManager.Services
{
    public static class Authenticator
    {
        public static bool AuthenticateUser()
        {
            string masterPassword = ReadPassword();
            return masterPassword == CredentialConstants.APPLICATION_PASSWORD;
        }

        private static string ReadPassword()
        {
            SecureString password = new();
            Console.Write(AppConstants.ENTER_PASSWORD);
            while (true)
            {
                ConsoleKeyInfo cki = Console.ReadKey(true);
                if (cki.Key == ConsoleKey.Enter)
                    break;

                if (cki.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password.RemoveAt(password.Length - 1);
                    Console.Write("\b \b");
                    continue;
                }

                password.AppendChar(cki.KeyChar);
                Console.Write("*");
            }
            Console.WriteLine();

            IntPtr ptr = System.Runtime.InteropServices.Marshal.SecureStringToBSTR(password);
            try
            {
                return System.Runtime.InteropServices.Marshal.PtrToStringBSTR(ptr) ?? string.Empty;
            }
            finally
            {
                System.Runtime.InteropServices.Marshal.ZeroFreeBSTR(ptr);
            }
        }
    }
}
