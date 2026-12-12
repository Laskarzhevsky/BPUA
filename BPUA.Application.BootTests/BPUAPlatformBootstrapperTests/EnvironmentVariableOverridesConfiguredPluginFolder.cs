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
        /// Verifies that environment variables participate in configuration composition and can
        /// override the <c>PluginFolder</c> value from JSON files. This matters because deployed
        /// hosts often redirect plugin locations without changing packaged configuration files,
        /// and the bootstrapper relies on <c>AddEnvironmentVariables()</c> for that last-mile override.
        /// </summary>
        [TestMethod]
        public async Task EnvironmentVariableOverridesConfiguredPluginFolder()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"Plugins/Base\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);
            scope.SetEnvironmentVariable("PluginFolder", "Plugins/EnvOverride");
            scope.CreateDirectory(Path.Combine("Plugins", "EnvOverride"));

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication application = BpuaApplication.Instance;
            string expectedPath = Path.GetFullPath(Path.Combine(scope.RootPath, "Plugins", "EnvOverride"));

            Assert.AreEqual(expectedPath, application.PathToFolderWithDynamicAssemblies);
        }
    }
}
