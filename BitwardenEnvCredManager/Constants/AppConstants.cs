namespace BitwardenEnvCredManager.Constants
{
    public static class AppConstants
    {
        public const string BITWARDEN_TOKEN_MENU_TITLE = "=== Bitwarden Token Onboarding/Offboarding ===";
        public const string CREDENTIALS_OFFBOARDED_MESSAGE = "\nAll environment tokens removed successfully (UAT, PROD, ORG ID).";
        public const string DEFAULT_CREDENTIALS_ONBOARDED_MESSAGE = "\nAll default environment tokens (UAT, PROD, ORG ID) onboarded successfully.";
        public const string ENTER_PASSWORD = "Enter password: ";
        public const string EXIT_APPLICATION = "5. Exit                   - Close the application";
        public const string EXITED = "Exited";
        public const string INVALID_OPTION_SELECTED = "Invalid option. Please enter a number between 1 and 5.";
        public const string INVALID_PASSWORD = "Invalid password. Exiting.";
        public const string MANAGE_CREDENTIALS = "4. Manage Credentilas     - Add or update tokens/Org ID for specific project environments";
        public const string MANUAL_TOKEN_ENTER_CHOICE = "Enter choice: ";
        public const string MANUAL_TOKEN_ENTRY_PROMPT = "Select environment for manual token entry:";
        public const string MANUAL_TOKEN_INVALID_OPTION = "Invalid option. Please enter 1, 2, 3 or 4.";
        public const string MANUAL_TOKEN_OPTION_BOTH = " 3) Both Environments";
        public const string MANUAL_TOKEN_OPTION_ORGID = " 4) Organization ID only";
        public const string MANUAL_TOKEN_OPTION_PROD = " 2) Production Environment";
        public const string MANUAL_TOKEN_OPTION_UAT = " 1) UAT Environment";
        public const string MENU_PROMPT = "Select an option: ";
        public const string OFFBOARD_CREDENTIALS = "2. Offboard Credentilas   - Remove Access Token and Organization ID from environment";
        public const string ONBOARD_CREDENTIALS = "1. Onboard Credentilas    - Set Access Token and Organization ID in environment";
        public const string ORG_ID_ENV_KEY = "ASCENDCANADA_BITWARDEN_ORG_ID";
        public const string ORGANIZATION = "Organization ID";
        public const string PROD = "PROD";
        public const string PROD_ACCESS_TOKEN_ENV_KEY = "PROD_ASCENDCANADA_BITWARDEN_ACCESS_TOKEN";
        public const string SECRETMANAGER_MENU_TITLE = "\n========================== Secret Manager Credentials Menu ==========================";
        public const string UAT = "UAT";
        public const string UAT_ACCESS_TOKEN_ENV_KEY = "UAT_ASCENDCANADA_BITWARDEN_ACCESS_TOKEN";
        public const string VALIDATE_STATUS = "3. Validate Status        - Check current Access Token and Org ID status";
        public const string TOKEN_NOT_ENTERED_MESSAGE = "No token entered. No changes made.";
    }
}

