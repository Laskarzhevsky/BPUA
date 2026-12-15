using BPUA.Account.Contracts.BL;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// Provides functionality of the transition handler for  the "SwitchingToPasswordReset" transition of the account use case in the business logic application layer
    /// </summary>
    public partial class SwitchingToPasswordResetRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Switching to password reset request
        /// </summary>
        async Task SwitchingToPasswordReset()
        {
            await RaiseServiceRequestEventAsync(RequestNames.SWITCHING_TO_PASSWORD_RESET);
        }
        #endregion
    }
}
