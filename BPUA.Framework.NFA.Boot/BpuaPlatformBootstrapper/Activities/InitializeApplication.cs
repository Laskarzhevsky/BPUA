using BPUA.Framework.Bridge.Orchestration;
using BPUA.Framework.FA.Abstractions;

namespace BPUA.Framework.NFA.Boot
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
            BPUA.Framework.Bridge.Orchestration.BpuaApplicationInstance application = new BPUA.Framework.Bridge.Orchestration.BpuaApplicationInstance();
            application.Initialize(ApplicationConfiguration, PathToFolderWithDynamicAssemblies);
            BPUA.Framework.FA.Abstractions.BpuaApplication.Initialize(application);
        }
        #endregion
    }
}
