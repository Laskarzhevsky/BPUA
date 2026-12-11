using BPUA.Account.Contracts;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// ChangingPassword request handler
    /// </summary>
    public partial class ChangingPasswordRequestHandler
    {
        #region Private Methods
        /// <summary>
        /// Change password request
        /// </summary>
        async Task ChangingPassword()
        {
            await RaiseServiceRequestEventAsync(TransitionsNames.CHANGING_PASSWORD);
        }
        #endregion
    }
}
