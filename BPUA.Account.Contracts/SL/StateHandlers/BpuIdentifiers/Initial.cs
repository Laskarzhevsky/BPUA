using BPUA.Framework.FA.Abstractions;

namespace BPUA.Account.Contracts.SL.StateHandlers
{
    /// <summary>
    /// Defines Initial BPU identifier
    /// </summary>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets Initial BPU identifier
        /// </summary>
        public static IBpuIdentifier Initial
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.SL;
                bpuIdentifier.StateName = BPUA.Framework.FA.Abstractions.StateNames.INITIAL;

                return bpuIdentifier;
            }
        }
        #endregion
    }
}
