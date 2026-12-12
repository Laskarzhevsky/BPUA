using BPUA.Framework.NFA.Boot;
using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.Bridge.Orchestration;

using BPUA.Framework.Tests.Infrastructure;

using Xunit;

namespace BPUA.Framework.NFA.BootTests
{
    public partial class BpuaPlatformBootstrapperTests
    {
        /// <summary>
        /// Verifies that the bootstrapper normalizes relative plugin paths before storing them in
        /// application state. This matters because configuration may contain <c>.</c> or <c>..</c>
        /// segments, yet downstream code should receive one stable absolute path instead of having
        /// to interpret every relative variant on its own.
        /// </summary>
        [Fact]
        public async Task BootBPUAPlatform_NormalizesRelativePluginFolderPath()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"./Plugins/../Plugins/Normalized\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);
            scope.CreateDirectory(Path.Combine("Plugins", "Normalized"));

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication application = BpuaApplication.Instance;
            string expectedPath = Path.GetFullPath(Path.Combine(scope.RootPath, "Plugins", "Normalized"));

            Assert.Equal(expectedPath, application.PathToFolderWithDynamicAssemblies);
        }
    }
}
