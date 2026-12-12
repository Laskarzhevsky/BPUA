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
        /// Verifies that boot still succeeds when <c>appsettings.{Environment}.json</c> is absent.
        /// The environment-specific file is intentionally optional in configuration loading, so the
        /// bootstrapper should fall back to the base <c>appsettings.json</c> values rather than fail.
        /// This protects simple deployments that rely only on the base configuration file.
        /// </summary>
        [Fact]
        public async Task BootBPUAPlatform_WhenEnvironmentSpecificSettingsFileIsMissing_UsesBaseConfiguration()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"Plugins/BaseOnly\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson, "Staging");
            scope.CreateDirectory(Path.Combine("Plugins", "BaseOnly"));

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication application = BpuaApplication.Instance;
            string expectedPath = Path.GetFullPath(Path.Combine(scope.RootPath, "Plugins", "BaseOnly"));

            Assert.Equal(expectedPath, application.PathToFolderWithDynamicAssemblies);
        }
    }
}
