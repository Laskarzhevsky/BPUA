using BPUA.Account.Contracts.DAL;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "SwitchingToPasswordReset" transition of the account use case in the data access logic application layer
    /// </summary>
    public partial class SwitchingToPasswordResetRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Switching to password reset request
        /// </summary>
        async Task SwitchingToPasswordReset()
        {
            await Task.CompletedTask;
        }
        #endregion
    }
}
