using BPUA.Account.Contracts.DAL;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "ChangingPassword" transition of the account use case in the data access logic application layer
    /// </summary>
    public partial class ChangingPasswordRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Changing password request
        /// </summary>
        async Task ChangingPassword()
        {
            await Task.CompletedTask;
        }
        #endregion
    }
}
