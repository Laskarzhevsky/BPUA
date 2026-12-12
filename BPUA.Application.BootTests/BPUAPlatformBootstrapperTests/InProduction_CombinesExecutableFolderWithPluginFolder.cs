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
        /// Verifies that in non-development mode the bootstrapper treats the configured
        /// <c>PluginFolder</c> as a path relative to the executable folder supplied by the host.
        /// This is the production deployment behavior: plugins are expected to be located next to,
        /// or underneath, the deployed application rather than the source content root.
        /// </summary>
        [TestMethod]
        public async Task InProduction_CombinesExecutableFolderWithPluginFolder()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"Plugins/Runtime\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);
            string executableRoot = scope.CreateDirectory("ExecutableRoot");
            File.Copy(Path.Combine(scope.RootPath, "appsettings.json"), Path.Combine(executableRoot, "appsettings.json"));
            Directory.CreateDirectory(Path.Combine(executableRoot, "Plugins", "Runtime"));

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(executableRoot);

            IBpuaApplication application = BpuaApplication.Instance;
            string expectedPath = Path.GetFullPath(Path.Combine(executableRoot, "Plugins", "Runtime"));

            Assert.AreEqual(expectedPath, application.PathToFolderWithDynamicAssemblies);
        }
    }
}
