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
        /// Verifies that the bootstrapper preloads the core static BPUA assemblies and passes them
        /// to the registered <c>UseCaseActivator</c>. These assemblies provide the platform's built-in
        /// logic layers and orchestration services, so they must already be available before any
        /// dynamic use case activation begins.
        /// </summary>
        [TestMethod]
        public async Task RegistersExpectedStaticAssembliesInServiceRegistry()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"Plugins\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);
            scope.CreateDirectory("Plugins");

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication application = BpuaApplication.Instance;
            IServiceRegistry serviceRegistry = application.ServiceRegistry;
            Assert.IsTrue(serviceRegistry.HasAssemblyFacet(typeof(BPUA.Framework.FA.BusinessLogic.AssemblyReference).Assembly.FullName!, AssemblyFacet.Services));
            Assert.IsTrue(serviceRegistry.HasAssemblyFacet(typeof(BPUA.Framework.FA.DataAccessLogic.AssemblyReference).Assembly.FullName!, AssemblyFacet.Services));
            Assert.IsTrue(serviceRegistry.HasAssemblyFacet(typeof(BPUA.Framework.FA.DataProcessingLogic.AssemblyReference).Assembly.FullName!, AssemblyFacet.Services));
            Assert.IsTrue(serviceRegistry.HasAssemblyFacet(typeof(BPUA.Framework.Bridge.Orchestration.AssemblyReference).Assembly.FullName!, AssemblyFacet.Services));
        }
    }
}
