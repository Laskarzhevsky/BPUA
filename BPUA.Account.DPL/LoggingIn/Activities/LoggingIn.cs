using BPUA.Account.Contracts.DPL;

using System.Threading.Tasks;

namespace BPUA.Account.DPL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "LoggingIn" transition of the account use case in the data processing logic application layer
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
