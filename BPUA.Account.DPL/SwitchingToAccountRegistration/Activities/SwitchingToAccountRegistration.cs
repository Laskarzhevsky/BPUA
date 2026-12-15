using BPUA.Account.Contracts.DPL;

using System.Threading.Tasks;

namespace BPUA.Account.DPL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "SwitchingToAccountRegistration" transition of the account use case in the data processing logic application layer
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
