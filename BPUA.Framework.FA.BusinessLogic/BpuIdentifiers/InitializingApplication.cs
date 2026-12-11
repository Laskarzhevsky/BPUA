using BPUA.Framework.FA.Abstractions;

namespace BPUA.Framework.FA.BusinessLogic
{
    /// <summary>
    /// Defines InitializingApplication BPU identifier
    /// </summary>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets InitializingApplication BPU identifier
        /// </summary>
        public static IBpuIdentifier InitializingApplication
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Framework.FA.Abstractions.UseCaseNames.APPLICATION;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.BL;
                bpuIdentifier.TransitionName = BPUA.Framework.FA.Abstractions.TransitionsNames.INITIALIZING_APPLICATION;

                return bpuIdentifier;
            }
        }
        #endregion
    }
}
