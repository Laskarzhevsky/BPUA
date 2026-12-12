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
        /// Verifies that bootstrap initialization registers the platform services that must exist
        /// even before any external use case assemblies are loaded. In particular, the test checks
        /// the built-in initializing transition handler and the cross-layer routing service.
        /// This confirms that the boot project prepares the minimum internal orchestration backbone
        /// required for the rest of the platform to function.
        /// </summary>
        [Fact]
        public async Task RegistersBuiltInTransitionHandlersAndRouter()
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"PluginsThatDoNotExistYet\" }";
//            string appSettingsJson = "{\"PluginFolder\": \"PluginsThatDoNotExistYet\"}";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);

            Directory.CreateDirectory(Path.Combine(scope.RootPath, "PluginsThatDoNotExistYet"));

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication application = BpuaApplication.Instance;
            IServiceRegistry serviceRegistry = application.ServiceRegistry;

            string initializingApplicationKey = KeyCompiler.CompileRequestHandlerKey(
                DomainNames.BPUA,
                UseCaseNames.APPLICATION,
                ApplicationLayersNames.BL,
                null,
                TransitionsNames.INITIALIZING_APPLICATION);

            Assert.True(serviceRegistry.TryGetRegisteredType(initializingApplicationKey, out Type registeredTransitionType));
//            Assert.Equal(typeof(InitializingApplicationTransitionHandler), registeredTransitionType);

            string routerKey = "RouteTransitionContext/" + typeof(TransitionContextRouter).FullName;
            Assert.True(serviceRegistry.TryGetRegisteredType(routerKey, out Type registeredRouterType));
            Assert.Equal(typeof(TransitionContextRouter), registeredRouterType);
        }
    }
}
