using System.Threading.Tasks;

using BPUA.Framework.FA.Abstractions;
using BPUA.Application.Orchestration;

namespace BPUA.Application.Boot
{
    /// <summary>
    /// Provides BPUA platform bootstrapper functionality
    /// </summary>
    public partial class BpuaPlatformBootstrapper
    {
        #region Methods
        /// <summary>
        /// Initializes hosted application layers
        /// </summary>
        async Task InitializeHostedApplicationLayers()
        {
            IBpuaApplication application = BPUA.Framework.FA.Abstractions.BpuaApplication.Instance;
            await application.InitializeHostedApplicationLayers();
        }
        #endregion
    }
}
