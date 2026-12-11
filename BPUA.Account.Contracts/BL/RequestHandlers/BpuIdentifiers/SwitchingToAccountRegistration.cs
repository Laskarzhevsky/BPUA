using BPUA.Framework.FA.Abstractions;

namespace BPUA.Account.Contracts.BL.RequestHandlers
{
    /// <summary>
    /// Defines SwitchingToAccountRegistration BPU identifier
    /// </summary>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets SwitchingToAccountRegistration BPU identifier
        /// </summary>
        public static IBpuIdentifier SwitchingToAccountRegistration
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.BL;
                bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.SWITCHING_TO_ACCOUNT_REGISTRATION;
                
                return bpuIdentifier;
            }
        }
        #endregion
    }
}
