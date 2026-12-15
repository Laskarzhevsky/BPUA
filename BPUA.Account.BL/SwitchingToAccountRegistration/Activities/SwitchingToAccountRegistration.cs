using BPUA.Account.Contracts.BL;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "SwitchingToAccountRegistration" transition of the account use case in the business logic application layer
    /// </summary>
    public partial class SwitchingToAccountRegistrationRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Switching to account registration request
        /// </summary>
        async Task SwitchingToAccountRegistration()
        {
            await RaiseServiceRequestEventAsync(RequestNames.SWITCHING_TO_ACCOUNT_REGISTRATION);
        }
        #endregion
    }
}
