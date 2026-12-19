using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.PocoDataSetExtensions;

using System;
using System.Threading.Tasks;


namespace BPUA.Account.SL
{
    /// <summary>
    /// Provides functionality of the state handler for "Initial" state of the account use case in the state logic application layer
    /// </summary>
    /// <remarks>The identification of the handler is generated in the Generated folder; this part holds its behaviour.</remarks>
    public partial class InitialStateHandler
    {
        #region Overridden Methods
        /// <summary>
        /// Processes request asynchronously
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            IRequestMetadata? requestMetadata = RequestTransitionContext.GetCurrentRequestMetadata();
            if (requestMetadata == null)
            {
                throw new InvalidOperationException("Request metadata is not available in the current request context.");
            }

            if (requestMetadata.TransitionName == BPUA.Account.Contracts.TransitionsNames.SWITCHING_TO_ACCOUNT_REGISTRATION)
            {
                await SwitchingToAccountRegistration();
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Switches to account registration
        /// </summary>
        public async Task SwitchToAccountRegistration()
        {
            await SwitchingToAccountRegistration();
        }
        #endregion
    }
}
