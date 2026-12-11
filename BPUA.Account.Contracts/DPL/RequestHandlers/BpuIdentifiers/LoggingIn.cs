using BPUA.Framework.FA.Abstractions;

namespace BPUA.Account.Contracts.DPL.RequestHandlers
{
    /// <summary>
    /// Defines LoggingIn BPU identifier
    /// </summary>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets LoggingIn BPU identifier
        /// </summary>
        public static IBpuIdentifier LoggingIn
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DPL;
                bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.LOGGING_IN;
                
                return bpuIdentifier;
            }
        }
        #endregion
    }
}
