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
        /// Verifies that in development mode the bootstrapper uses the <c>PluginFolder</c>
        /// value exactly as configured in application settings, resolving it relative to the
        /// current content root rather than rebasing it to a runtime executable folder.
        /// This protects the expected developer workflow where plugins live under the solution
        /// or web application root during local execution.
        /// </summary>
        [TestMethod]
        public async Task InDevelopment_UsesPluginFolderAsConfigured()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"Plugins/DevRoot\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);
            scope.CreateDirectory(Path.Combine("Plugins", "DevRoot"));

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication application = BpuaApplication.Instance;
            string expectedPath = Path.GetFullPath(Path.Combine(scope.RootPath, "Plugins", "DevRoot"));

            Assert.AreEqual(expectedPath, application.PathToFolderWithDynamicAssemblies);
        }
    }
}
