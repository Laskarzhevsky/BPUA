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
        /// Verifies that the bootstrapper registers an <c>IUseCaseActivator</c> instance into the
        /// application service registry and populates it with the information gathered during boot.
        /// The activator is expected to receive the loaded static assemblies, the assembly processors,
        /// and the resolved plugin folder so that later use case activation can continue from the
        /// exact runtime context established by the bootstrap phase.
        /// </summary>
        [TestMethod]
        public async Task RegistersUseCaseActivatorWithProcessorsAndPluginPath()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"Plugins\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);
            scope.CreateDirectory("Plugins");

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication application = BpuaApplication.Instance;
            IServiceRegistry serviceRegistry = application.ServiceRegistry;
            object? registeredObject;
            bool found = serviceRegistry.TryGetRegisteredObject(typeof(IUseCaseActivator).Name, out registeredObject);

            Assert.IsTrue(found);
            Assert.IsNotNull(registeredObject);
            Assert.AreEqual(typeof(UseCaseActivator), registeredObject.GetType());
            UseCaseActivator useCaseActivator = (UseCaseActivator)registeredObject;
            Assert.IsNotNull(useCaseActivator.ListOfAssemblyProcessors);
            Assert.IsTrue(useCaseActivator.ListOfAssemblyProcessors.Count > 0);
            Assert.AreEqual(application.PathToFolderWithDynamicAssemblies, useCaseActivator.PathToFolderWithDynamicAssemblies);
        }
    }
}
