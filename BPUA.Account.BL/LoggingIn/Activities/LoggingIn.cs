using BPUA.Account.Contracts.BL;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "LoggingIn" transition of the account use case in the business logic application layer
    /// </summary>
    public partial class LoggingInTransitionHandler
    {
        #region Private Methods
        /// <summary>
        /// Logging in request
        /// </summary>
        async Task LoggingIn()
        {
            await RaiseServiceRequestEventAsync(RequestNames.LOGGING_IN);
        }
        #endregion
    }
}
