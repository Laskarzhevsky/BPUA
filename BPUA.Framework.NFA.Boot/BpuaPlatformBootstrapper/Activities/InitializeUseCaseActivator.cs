using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.Bridge.Orchestration;

namespace BPUA.Framework.NFA.Boot
{
    /// <summary>
    /// Provides BPUA platform bootstrapper functionality
    /// </summary>
    public partial class BpuaPlatformBootstrapper
    {
        #region Methods
        /// <summary>
        /// Initializes use case activator
        /// </summary>
        void InitializeUseCaseActivator()
        {
            UseCaseActivator useCaseActivator = new UseCaseActivator();
            useCaseActivator.ListOfAssemblyProcessors = ListOfAssemblyProcessors;
            useCaseActivator.PathToFolderWithDynamicAssemblies = PathToFolderWithDynamicAssemblies;

            IServiceRegistry serviceRegistry = BPUA.Framework.FA.Abstractions.BpuaApplication.Instance.ServiceRegistry;
            serviceRegistry.RegisterObject(typeof(IUseCaseActivator).Name, useCaseActivator);
        }
        #endregion
    }
}
