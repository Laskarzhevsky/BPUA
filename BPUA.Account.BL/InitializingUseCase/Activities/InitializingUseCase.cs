using BPUA.Account.Contracts.BL;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "InitializingUseCase" transition of the account use case in the business logic application layer
    /// </summary>
    public partial class InitializingUseCaseRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Initializing use case request
        /// </summary>
        async Task InitializingUseCase()
        {
            await RaiseServiceRequestEventAsync(RequestNames.INITIALIZING_USE_CASE);
        }
        #endregion
    }
}
