using BPUA.Account.Contracts;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// InitializingUseCase request handler
    /// </summary>
    public partial class LoggingInTransitionHandler
    {
        #region Private Methods
        /// <summary>
        /// Logs in
        /// </summary>
        async Task LoggingIn()
        {
            await Task.CompletedTask;
        }
        #endregion
    }
}
