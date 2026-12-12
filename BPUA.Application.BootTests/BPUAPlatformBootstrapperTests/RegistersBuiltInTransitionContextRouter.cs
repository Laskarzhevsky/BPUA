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
        /// Verifies that boot registers the built-in transition-context router without
        /// requiring external use-case assemblies, and that callers can resolve it
        /// through the RouteTransitionContextEventArgs service contract.
        /// </summary>
        [TestMethod]
        public async Task RegistersBuiltInTransitionContextRouter()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"PluginsThatDoNotExistYet\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);

            Directory.CreateDirectory(Path.Combine(scope.RootPath, "PluginsThatDoNotExistYet"));

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication application = BpuaApplication.Instance;
            IServiceRegistry serviceRegistry = application.ServiceRegistry;

            string routerKey = "RouteTransitionContext/" + typeof(TransitionContextRouter).FullName;
            Assert.IsTrue(serviceRegistry.TryGetRegisteredType(routerKey, out Type registeredRouterType));
            Assert.AreEqual(typeof(TransitionContextRouter), registeredRouterType);

            IBpuaService? router = serviceRegistry.GetBpuaService(typeof(RouteTransitionContextEventArgs));
            Assert.IsNotNull(router);
            Assert.AreEqual(typeof(TransitionContextRouter), router.GetType());
            await using (router as IAsyncDisposable)
            {
                // Resolution is sufficient; executing a transition needs a business context.
            }
        }
    }
}
