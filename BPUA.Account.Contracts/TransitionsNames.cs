namespace BPUA.Account.Contracts
{
    /// <summary>
    /// Defines transition names
    /// </summary>
    public class TransitionsNames : BPUA.Framework.FA.Abstractions.TransitionsNames
    {
        /// <summary>
        /// Defines changing password transition name
        /// </summary>
        public static string CHANGING_PASSWORD = "ChangingPassword";

        /// <summary>
        /// Defines logging in transition name
        /// </summary>
        public static string LOGGING_IN = "LoggingIn";

        /// <summary>
        /// Defines registering transition name
        /// </summary>
        public static string REGISTERING = "Registering";

        /// <summary>
        /// Defines resetting password transition name
        /// </summary>
        public static string RESETTING_PASSWORD = "ResettingPassword";

        /// <summary>
        /// Defines switching to account registration transition name
        /// </summary>
        public static string SWITCHING_TO_ACCOUNT_REGISTRATION = "SwitchingToAccountRegistration";

        /// <summary>
        /// Definnes switching to password change transition name
        /// </summary>
        public static string SWITCHING_TO_PASSWORD_CHANGE = "SwitchingToPasswordChange";

        /// <summary>
        /// Definnes switching to password reset transition name
        /// </summary>
        public static string SWITCHING_TO_PASSWORD_RESET = "SwitchingToPasswordReset";
    }
}
