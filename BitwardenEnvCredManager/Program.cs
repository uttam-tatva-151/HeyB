using BitwardenEnvCredManager.Constants;
using BitwardenEnvCredManager.Services;
using System.Security;

class Program
{
    static void Main()
    {
        Console.WriteLine(AppConstants.BITWARDEN_TOKEN_MENU_TITLE);

        if (!Authenticator.AuthenticateUser())
        {
            Console.WriteLine(AppConstants.INVALID_PASSWORD);
            Console.ReadKey();
            return;
        }

        SecretManager manager = new(CredentialConstants.BITWARDEN_RSA_PUBLIC_KEY);

        MenuManager.RunMenu(manager);
    }
     
}
