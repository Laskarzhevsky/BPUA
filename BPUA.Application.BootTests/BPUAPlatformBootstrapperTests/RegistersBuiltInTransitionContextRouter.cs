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
        /// Verifies that boot registers the built-in transition-context router without
        /// requiring external use-case assemblies, and that callers can resolve it
        /// through the RouteTransitionContextEventArgs service contract.
        /// </summary>
        [Fact]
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
            Assert.True(serviceRegistry.TryGetRegisteredType(routerKey, out Type registeredRouterType));
            Assert.Equal(typeof(TransitionContextRouter), registeredRouterType);

            IBpuaService? router = serviceRegistry.GetBpuaService(typeof(RouteTransitionContextEventArgs));
            Assert.IsType<TransitionContextRouter>(router);
            await using (router as IAsyncDisposable)
            {
                // Resolution is sufficient; executing a transition needs a business context.
            }
        }
    }
}
