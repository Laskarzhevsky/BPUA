using BPUA.Account.Contracts.DAL;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "ResettingPassword" transition of the account use case in the data access logic application layer
    /// </summary>
    public partial class ResettingPasswordRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Resetting password request
        /// </summary>
        async Task ResettingPassword()
        {
            await Task.CompletedTask;
        }
        #endregion
    }
}
