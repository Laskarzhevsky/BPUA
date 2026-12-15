using BPUA.Account.Contracts.BL;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "ResettingPassword" transition of the account use case in the business logic application layer
    /// </summary>
    public partial class ResettingPasswordRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Resetting password request
        /// </summary>
        async Task ResettingPassword()
        {
            await RaiseServiceRequestEventAsync(RequestNames.RESETTING_PASSWORD);
        }
        #endregion
    }
}
