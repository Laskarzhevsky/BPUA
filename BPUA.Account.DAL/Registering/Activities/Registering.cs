using BPUA.Account.Contracts.DAL;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "Registering" transition of the account use case in the data access logic application layer
    /// </summary>
    public partial class RegisteringRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Registering request
        /// </summary>
        async Task Registering()
        {
            await Task.CompletedTask;
        }
        #endregion
    }
}
