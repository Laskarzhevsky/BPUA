using BPUA.Framework.FA.Abstractions;

namespace BPUA.Account.Contracts.DPL.RequestHandlers
{
    /// <summary>
    /// Defines InitializingUseCase BPU identifier
    /// </summary>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets InitializingUseCase BPU identifier
        /// </summary>
        public static IBpuIdentifier InitializingUseCase
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DPL;
                bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.INITIALIZING_USE_CASE;
                
                return bpuIdentifier;
            }
        }
        #endregion
    }
}
