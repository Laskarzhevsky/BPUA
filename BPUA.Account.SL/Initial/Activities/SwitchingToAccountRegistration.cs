using BPUA.Account.Contracts.SL;

using System.Threading.Tasks;

namespace BPUA.Account.SL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "SwitchingToAccountRegistration" transition of the account use case in the business logic application layer
    /// </summary>
    public partial class InitialStateHandler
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
