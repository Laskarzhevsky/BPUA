using BPUA.Account.Contracts;

using System.Threading.Tasks;

namespace BPUA.Account.DPL
{
    /// <summary>
    /// ChangingPassword request handler
    /// </summary>
    public partial class ChangingPasswordRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Changes password
        /// </summary>
        async Task ChangingPassword()
        {
            await RaiseServiceRequestEventAsync(TransitionsNames.CHANGING_PASSWORD);
        }
        #endregion
    }
}
