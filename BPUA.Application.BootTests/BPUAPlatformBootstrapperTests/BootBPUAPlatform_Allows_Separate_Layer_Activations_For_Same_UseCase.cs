using BPUA.Framework.NFA.Boot;
using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.Bridge.Orchestration;

using BPUA.Framework.Tests.Infrastructure;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BPUA.Framework.NFA.BootTests
{
    public partial class BpuaPlatformBootstrapperTests
    {
        [TestMethod]
        public async Task BootBPUAPlatform_Allows_Separate_Layer_Activations_For_Same_UseCase()
        {
            string buildFolder = Helpers.FindBuildFolder();
            string pluginFolderPath = Path.Combine(buildFolder, "PluginFolder");
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"" + Helpers.EscapeJson(pluginFolderPath) + "\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication application = BpuaApplication.Instance;

            IBpuIdentifier bpuaIdentifier = new BpuIdentifier();
            bpuaIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
            bpuaIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
            bpuaIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.BL;
            bpuaIdentifier.StateName = default!;
            bpuaIdentifier.TransitionName = BPUA.Framework.FA.Abstractions.TransitionsNames.INITIALIZING_USE_CASE;
            bpuaIdentifier.Breadcrumbs = "Libraries\\Setup\\Administration";

            UseCaseActivationResult useCaseActivationResult = await ((BpuaApplication)application).ActivateUseCaseAsync(bpuaIdentifier);
            Assert.IsTrue(useCaseActivationResult.Succeeded, string.Join(System.Environment.NewLine, useCaseActivationResult.Errors));

            IServiceRegistry serviceRegistry = application.ServiceRegistry;

            Assert.IsTrue(serviceRegistry.HasAssemblyFacet("BPUA.Account.BL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", AssemblyFacet.Services));
            Assert.IsFalse(serviceRegistry.HasAssemblyFacet("BPUA.Account.DPL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", AssemblyFacet.Services));
            Assert.IsFalse(serviceRegistry.HasAssemblyFacet("BPUA.Account.DAL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", AssemblyFacet.Services));
            bpuaIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
            bpuaIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
            bpuaIdentifier.ApplicationLayerName = ApplicationLayersNames.DPL;
            bpuaIdentifier.StateName = default!;
            bpuaIdentifier.TransitionName = BPUA.Framework.FA.Abstractions.TransitionsNames.INITIALIZING_USE_CASE;
            bpuaIdentifier.Breadcrumbs = @"Libraries\Setup\Administration";

            useCaseActivationResult = await ((BpuaApplication)application).ActivateUseCaseAsync(bpuaIdentifier);
            Assert.IsTrue(useCaseActivationResult.Succeeded, string.Join(System.Environment.NewLine, useCaseActivationResult.Errors));

            serviceRegistry = application.ServiceRegistry;

            Assert.IsTrue(serviceRegistry.HasAssemblyFacet("BPUA.Account.BL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", AssemblyFacet.Services));
            Assert.IsTrue(serviceRegistry.HasAssemblyFacet("BPUA.Account.DPL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", AssemblyFacet.Services));
            Assert.IsFalse(serviceRegistry.HasAssemblyFacet("BPUA.Account.DAL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", AssemblyFacet.Services));

            bpuaIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
            bpuaIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
            bpuaIdentifier.ApplicationLayerName = ApplicationLayersNames.DAL;
            bpuaIdentifier.StateName = default!;
            bpuaIdentifier.TransitionName = BPUA.Framework.FA.Abstractions.TransitionsNames.INITIALIZING_USE_CASE;
            bpuaIdentifier.Breadcrumbs = @"Libraries\Setup\Administration";

            useCaseActivationResult = await ((BpuaApplication)application).ActivateUseCaseAsync(bpuaIdentifier);
            Assert.IsTrue(useCaseActivationResult.Succeeded, string.Join(System.Environment.NewLine, useCaseActivationResult.Errors));

            serviceRegistry = application.ServiceRegistry;

            Assert.IsTrue(serviceRegistry.HasAssemblyFacet("BPUA.Account.BL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", AssemblyFacet.Services));
            Assert.IsTrue(serviceRegistry.HasAssemblyFacet("BPUA.Account.DPL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", AssemblyFacet.Services));
            Assert.IsTrue(serviceRegistry.HasAssemblyFacet("BPUA.Account.DAL, Version=1.0.0.0, Culture=neutral, PublicKeyToken=null", AssemblyFacet.Services));
        }
    }
}
