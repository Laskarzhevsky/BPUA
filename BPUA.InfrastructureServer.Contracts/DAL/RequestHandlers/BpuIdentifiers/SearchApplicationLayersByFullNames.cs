using BPUA.Framework.FA.Abstractions;

namespace BPUA.InfrastructureServer.Contracts.DAL.RequestHandlers
{
    /// <summary>
    /// Defines SearchApplicationLayersByFullNames BPU identifier 
    /// </summary>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets SearchApplicationLayersByFullNames BPU identifier
        /// </summary>
        public static IBpuIdentifier SearchApplicationLayersByFullNames
        {
            get 
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.InfrastructureServer.Contracts.UseCaseName.INFRASTRUCTURE_SERVER;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DAL;
                bpuIdentifier.TransitionName = BPUA.InfrastructureServer.Contracts.TransitionsNames.SEARCHING_APPLICATION_LAYERS_BY_FULL_NAMES;

                return bpuIdentifier;
            }
        }
        #endregion
    }
}
