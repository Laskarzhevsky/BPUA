using BPUA.Account.Contracts.DPL;

using System.Threading.Tasks;

namespace BPUA.Account.DPL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "ResettingPassword" transition of the account use case in the data processing logic application layer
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
