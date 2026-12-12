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
        /// Verifies that boot fails fast when the configured plugin folder resolves to a directory
        /// that does not exist on disk. A clear startup exception is preferable here because the
        /// platform cannot discover dynamic use-case assemblies from a missing location and should
        /// not continue in a partially booted state that hides the deployment problem.
        /// </summary>
        [Fact]
        public async Task BootBPUAPlatform_Throws_WhenResolvedPluginDirectoryDoesNotExist()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"Plugins/Missing\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);
            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();

            DirectoryNotFoundException exception = await Assert.ThrowsAsync<DirectoryNotFoundException>(async () =>
            {
                await bootstrapper.BootBpuaPlatform(scope.RootPath);
            });

            Assert.Contains("Plugins", exception.Message, StringComparison.OrdinalIgnoreCase);
        }
    }
}
