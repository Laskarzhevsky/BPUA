using BPUA.Framework.FA.Abstractions;

namespace BPUA.Account.Contracts.SL.StateHandlers
{
    /// <summary>
    /// Defines Registered BPU identifier
    /// </summary>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets Registered BPU identifier
        /// </summary>
        public static IBpuIdentifier Registered
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.SL;
                bpuIdentifier.StateName = BPUA.Account.Contracts.StateNames.REGISTERED;

                return bpuIdentifier;
            }
        }
        #endregion
    }
}
