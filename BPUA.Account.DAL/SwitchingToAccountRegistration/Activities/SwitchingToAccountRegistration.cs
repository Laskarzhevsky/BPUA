using BPUA.Account.Contracts.DAL;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "SwitchingToAccountRegistration" transition of the account use case in the data access logic application layer
    /// </summary>
    public partial class SwitchingToAccountRegistrationRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Switching to account registration request
        /// </summary>
        async Task SwitchingToAccountRegistration()
        {
            await Task.CompletedTask;
        }
        #endregion
    }
}
