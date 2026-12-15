using BPUA.Account.Contracts.BL;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "ChangingPassword" transition of the account use case in the business logic application layer
    /// </summary>
    public partial class ChangingPasswordRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Changing password request
        /// </summary>
        async Task ChangingPassword()
        {
            await RaiseServiceRequestEventAsync(RequestNames.CHANGING_PASSWORD);
        }
        #endregion
    }
}
