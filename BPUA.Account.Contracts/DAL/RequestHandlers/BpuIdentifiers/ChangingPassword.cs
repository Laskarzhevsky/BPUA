using BPUA.Framework.FA.Abstractions;

namespace BPUA.Account.Contracts.DAL.RequestHandlers
{
    /// <summary>
    /// Defines ChangingPassword BPU identifier
    /// </summary>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets ChangingPassword BPU identifier
        /// </summary>
        public static IBpuIdentifier ChangingPassword
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DAL;
                bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.CHANGING_PASSWORD;
                
                return bpuIdentifier;
            }
        }
        #endregion
    }
}
