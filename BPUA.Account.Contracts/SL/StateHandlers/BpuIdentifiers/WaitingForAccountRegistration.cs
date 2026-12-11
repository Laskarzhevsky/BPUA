using BPUA.Framework.FA.Abstractions;

namespace BPUA.Account.Contracts.SL.StateHandlers
{
    /// <summary>
    /// Defines WaitingForAccountRegistration BPU identifier
    /// </summary>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets WaitingForAccountRegistration BPU identifier
        /// </summary>
        public static IBpuIdentifier WaitingForAccountRegistration
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.SL;
                bpuIdentifier.StateName = BPUA.Account.Contracts.StateNames.WAITING_FOR_ACCOUNT_REGISTRATION;

                return bpuIdentifier;
            }
        }
        #endregion
    }
}
