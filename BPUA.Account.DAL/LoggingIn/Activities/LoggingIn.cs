using BPUA.Account.Contracts.DAL;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "LoggingIn" transition of the account use case in the data access logic application layer
    /// </summary>
    public partial class LoggingInTransitionHandler
    {
        #region Private Methods
        /// <summary>
        /// Logging in request
        /// </summary>
        async Task LoggingIn()
        {
            await Task.CompletedTask;
        }
        #endregion
    }
}
