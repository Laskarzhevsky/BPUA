using BPUA.Account.Contracts.DPL;

using System.Threading.Tasks;

namespace BPUA.Account.DPL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "ChangingPassword" transition of the account use case in the data processing logic application layer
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
