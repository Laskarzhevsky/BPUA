using BPUA.Account.Contracts;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// InitializingUseCase request handler
    /// </summary>
    public partial class LoggingInTransitionHandler
    {
        #region Private Methods
        /// <summary>
        /// Initializes use case
        /// </summary>
        async Task LoggingIn()
        {
            await RaiseServiceRequestEventAsync(TransitionsNames.LOGGING_IN);
        }
        #endregion
    }
}
