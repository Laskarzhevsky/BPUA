namespace BPUA.Account.Contracts
{
    /// <summary>
    /// Defines state names
    /// </summary>
    public class StateNames : BPUA.Framework.FA.Abstractions.StateNames
    {
        /// <summary>
        /// Defines Logged In state name
        /// </summary>
        public static string LOGGED_IN = "LoggedIn";

        /// <summary>
        /// Defines registered state name
        /// </summary>
        public static string REGISTERED = "Registered";

        /// <summary>
        /// Defines waiting for account registration state name
        /// </summary>
        public static string WAITING_FOR_ACCOUNT_REGISTRATION = "WaitingForAccountRegistration";

        /// <summary>
        /// Defines waiting for password change state name
        /// </summary>
        public static string WAITING_FOR_PASSWORD_CHANGE = "WaitingForPasswordChange";

        /// <summary>
        /// Defines waiting for password reset state name
        /// </summary>
        public static string WAITING_FOR_PASSWORD_RESET = "WaitingForPasswordReset";
    }
}
