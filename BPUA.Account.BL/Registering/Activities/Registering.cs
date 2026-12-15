using BPUA.Account.Contracts.BL;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "Registering" transition of the account use case in the business logic application layer
    /// </summary>
    public partial class RegisteringRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Registering request
        /// </summary>
        async Task Registering()
        {
            await RaiseServiceRequestEventAsync(RequestNames.REGISTERING);
        }
        #endregion
    }
}
