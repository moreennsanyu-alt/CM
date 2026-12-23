
namespace ClinicManager.Win.Resources;

    public static class LoginText
    {
        public const string Title = "Sign in";
        public const string UserNameLabel = "User name";
        public const string PasswordLabel = "Password";
        public const string LoginButton = "Sign in";
        public const string UserNameRequired = "Enter your user name.";
        public const string UserNameLength = "User name must be 3–50 characters.";
        public const string PasswordRequired = "Enter your password.";

        public static string For(LoginResult result) => result switch
        {
            LoginResult.InvalidCredentials => "Invalid user name or password.",
            LoginResult.AccountLocked => "Your account is locked. Contact support.",
            LoginResult.NotActivated => "Your account isn't activated yet.",
            LoginResult.NoNetwork => "Can't reach the server. Check your connection.",
            LoginResult.Timeout => "The server took too long to respond.",
            LoginResult.ServerError => "Server error. Try again later.",
            _ => "Sign in failed."
        };
    }
