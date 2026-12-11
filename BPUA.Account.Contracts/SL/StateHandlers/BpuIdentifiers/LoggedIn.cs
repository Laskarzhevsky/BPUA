using BPUA.Framework.FA.Abstractions;

namespace BPUA.Account.Contracts.SL.StateHandlers
{
    /// <summary>
    /// Defines LoggedIn BPU identifier
    /// </summary>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets LoggedIn BPU identifier
        /// </summary>
        public static IBpuIdentifier LoggedIn
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.SL;
                bpuIdentifier.StateName = BPUA.Account.Contracts.StateNames.LOGGED_IN;

                return bpuIdentifier;
            }
        }
        #endregion
    }
}
