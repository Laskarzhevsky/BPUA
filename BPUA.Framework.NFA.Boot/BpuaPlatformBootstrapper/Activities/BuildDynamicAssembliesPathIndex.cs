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
        /// Builds the dynamic assemblies path index
        /// </summary>
        void BuildDynamicAssembliesPathIndex()
        {
            IBpuaApplication application = BPUA.Framework.FA.Abstractions.BpuaApplication.Instance;
            DynamicAssemblyPathIndexBuilder.BuildAssemblyPathIndex(application.PathToFolderWithDynamicAssemblies, application.ServiceRegistry);
        }
        #endregion
    }
}
