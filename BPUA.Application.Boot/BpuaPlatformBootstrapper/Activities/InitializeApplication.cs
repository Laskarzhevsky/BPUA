using BPUA.Application.Orchestration;
using BPUA.Framework.FA.Abstractions;

namespace BPUA.Application.Boot
{
    /// <summary>
    /// Provides BPUA platform bootstrapper functionality
    /// </summary>
    public partial class BpuaPlatformBootstrapper
    {
        #region Methods
        /// <summary>
        /// Initializes application
        /// </summary>
        void InitializeApplication()
        {
            BPUA.Application.Orchestration.BpuaApplication application = new BPUA.Application.Orchestration.BpuaApplication();
            application.Initialize(ApplicationConfiguration, PathToFolderWithDynamicAssemblies);
            BPUA.Framework.FA.Abstractions.BpuaApplication.Initialize(application);
        }
        #endregion
    }
}
