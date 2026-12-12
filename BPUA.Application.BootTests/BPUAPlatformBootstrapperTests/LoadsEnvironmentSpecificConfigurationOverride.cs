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
        /// Verifies that <c>appsettings.{Environment}.json</c> overrides the base configuration
        /// when <c>ASPNETCORE_ENVIRONMENT</c> is defined. The test proves that boot does not read
        /// only the base <c>appsettings.json</c>, but correctly honors environment-specific settings,
        /// which is important when plugin locations differ across local, test, staging, and production.
        /// </summary>
        [TestMethod]
        public async Task LoadsEnvironmentSpecificConfigurationOverride()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"Plugins/Base\" }";
            string environmentSpecificJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"Plugins/Tests\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson, "Integration", environmentSpecificJson);
            scope.CreateDirectory(Path.Combine("Plugins", "Tests"));

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication application = BpuaApplication.Instance;
            string expectedPath = Path.GetFullPath(Path.Combine(scope.RootPath, "Plugins", "Tests"));

            Assert.AreEqual(expectedPath, application.PathToFolderWithDynamicAssemblies);
        }
    }
}
