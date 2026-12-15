using BPUA.Account.Contracts.DPL;

using System.Threading.Tasks;

namespace BPUA.Account.DPL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "SwitchingToPasswordReset" transition of the account use case in the data processing logic application layer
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
