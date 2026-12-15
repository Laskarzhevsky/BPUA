using BPUA.Account.Contracts.BL;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "SwitchingToPasswordChange" transition of the account use case in the business logic application layer
    /// </summary>
    public partial class SwitchingToPasswordChangeRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Switching to password change request
        /// </summary>
        async Task SwitchingToPasswordChange()
        {
            await RaiseServiceRequestEventAsync(RequestNames.SWITCHING_TO_PASSWORD_CHANGE);
        }
        #endregion
    }
}
