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
        /// Verifies that boot fails fast when the required <c>PluginFolder</c> setting is missing.
        /// Without this setting the platform cannot determine where dynamic use case assemblies live,
        /// so silently continuing would produce a half-initialized runtime. The expected exception
        /// documents that this configuration value is mandatory.
        /// </summary>
        [Fact]
        public async Task BootBPUAPlatform_Throws_WhenPluginFolderSettingIsMissing()
        {
            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope("{}");
            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();

            ArgumentOutOfRangeException exception = await Assert.ThrowsAsync<ArgumentOutOfRangeException>(async () =>
            {
                await bootstrapper.BootBpuaPlatform(scope.RootPath);
            });

            Assert.Contains("PluginFolder", exception.Message, StringComparison.Ordinal);
        }
    }
}
