using BPUA.Account.Contracts.DAL;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "SwitchingToPasswordChange" transition of the account use case in the data access logic application layer
    /// </summary>
    public partial class SwitchingToPasswordChangeRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Switching to password change request
        /// </summary>
        async Task SwitchingToPasswordChange()
        {
            await Task.CompletedTask;
        }
        #endregion
    }
}
