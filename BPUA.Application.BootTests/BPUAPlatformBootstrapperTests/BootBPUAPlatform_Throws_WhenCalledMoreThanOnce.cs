using BPUA.Framework.NFA.Boot;
using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.Bridge.Orchestration;

using BPUA.Framework.Tests.Infrastructure;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BPUA.Framework.NFA.BootTests
{
    public partial class BpuaPlatformBootstrapperTests
    {
        /// <summary>
        /// Verifies that platform boot is treated as a one-time operation.
        /// Re-running the bootstrapper against an already initialized singleton application can
        /// mask startup bugs, duplicate registrations, and produce inconsistent runtime state,
        /// so this test documents the intended contract that a second boot attempt must fail fast.
        /// </summary>
        [TestMethod]
        public async Task BootBPUAPlatform_Throws_WhenCalledMoreThanOnce()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"Plugins\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);
            scope.CreateDirectory("Plugins");

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            await Assert.ThrowsExactlyAsync<InvalidOperationException>(async () =>
            {
                await bootstrapper.BootBpuaPlatform(scope.RootPath);
            });
        }
    }
}
