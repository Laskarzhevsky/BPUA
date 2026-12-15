using BPUA.Account.Contracts.DAL;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "InitializingUseCase" transition of the account use case in the data access logic application layer
    /// </summary>
    public partial class InitializingUseCaseRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Initializing use case request
        /// </summary>
        async Task InitializingUseCase()
        {
            await Task.CompletedTask;
        }
        #endregion
    }
}
