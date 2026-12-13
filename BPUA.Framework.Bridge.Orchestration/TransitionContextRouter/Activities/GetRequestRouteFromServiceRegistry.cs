using System;

using BPUA.Framework.FA.Abstractions;

namespace BPUA.Framework.Bridge.Orchestration
{
    /// <summary>
    /// Provides request to the next layer event handler functionality
    /// </summary>
    public partial class TransitionContextRouter
    {
        #region Private Methods
        /// <summary>
        /// Gets request route from service registry
        /// </summary>
        void GetRequestRouteFromServiceRegistry()
        {
            Type? requestRouteType = null;
            BpuaApplication!.ServiceRegistry.TryGetRegisteredRequestRouteType(BpuIdentifier, out requestRouteType);
            string? cachedRequestName = BpuIdentifier.RequestName;
            if (requestRouteType == null)
            {
                BpuIdentifier.RequestName = BPUA.Framework.FA.Abstractions.RequestNames.ANY;
                BpuaApplication!.ServiceRegistry.TryGetRegisteredRequestRouteType(BpuIdentifier, out requestRouteType);
            }

            if (requestRouteType == null)
            {
                BpuIdentifier.RequestName = cachedRequestName;
                BpuIdentifier.TransitionName = null;
                BpuaApplication!.ServiceRegistry.TryGetRegisteredRequestRouteType(BpuIdentifier, out requestRouteType);
            }

            if (requestRouteType == null)
            {
                throw new ApplicationException($"Transition is not registered for {BpuIdentifier.RequestName}_{BpuIdentifier.DomainName}_{BpuIdentifier.UseCaseName}_{BpuIdentifier.ApplicationLayerName}_{BpuIdentifier.StateName}_{BpuIdentifier.TransitionName}");
            }

            IRequestRoute? requestRoute = Activator.CreateInstance(requestRouteType) as IRequestRoute;
            if (requestRoute == null)
            {
                throw new ApplicationException($"Transition {BpuIdentifier.RequestName}_{BpuIdentifier.DomainName}_{BpuIdentifier.UseCaseName}_{BpuIdentifier.ApplicationLayerName}_{BpuIdentifier.StateName}_{BpuIdentifier.TransitionName} could not be instantiated.");
            }

            RequestRoute = requestRoute;
        }
        #endregion
    }
}
