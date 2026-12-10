using BPUA.Framework.FA.Abstractions;

namespace BPUA.InfrastructureServer.Contracts
{
    /// <summary>
    /// Defines RegisteringHost BPU identifier 
    /// </summary>
    public static class EndpointIdentifiers
    {
        /// <summary>
        /// Provides the identifier for the "Registering Host" endpoint.
        /// </summary>
        /// <returns>Identifier for the "Registering Host" endpoint.</returns>
        public static IBpuIdentifier RegisteringHost
        {
            get 
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.RequestName = BPUA.Framework.FA.Abstractions.RequestNames.ANY;
                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.InfrastructureServer.Contracts.UseCaseName.INFRASTRUCTURE_SERVER;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DPL;
                bpuIdentifier.StateName = default!;
                bpuIdentifier.TransitionName = BPUA.InfrastructureServer.Contracts.TransitionsNames.REGISTERING_HOST;

                return bpuIdentifier;
            }
        }
    }
}
