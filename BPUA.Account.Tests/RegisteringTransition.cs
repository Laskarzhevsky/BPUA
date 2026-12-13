using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.PocoDataSetExtensions;
using BPUA.Framework.FA.ProcessComponents;
using BPUA.Framework.NFA.Boot;
using BPUA.Framework.Tests.Infrastructure;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using PocoDataSet.Extensions;
using PocoDataSet.IData;

using System.Text;

namespace BPUA.Account.Tests
{
    [TestClass]
    public partial class AccountTests
    {
        [TestMethod]
        public async Task RegisteringTransition()
        {
            string buildFolder = Helpers.FindBuildFolder();
            string pluginFolderPath = Path.Combine(buildFolder, "PluginFolder");
            StringBuilder stringBuilder = new StringBuilder();

            stringBuilder.AppendLine("{");
            stringBuilder.AppendLine("  \"HostUrl\": \"http://localhost:5075\",");
            stringBuilder.AppendLine("  \"PluginFolder\": \"" + Helpers.EscapeJson(pluginFolderPath) + "\",");
            stringBuilder.AppendLine("  \"HostedApplicationLayers\":");
            stringBuilder.AppendLine("  [");
            stringBuilder.AppendLine("    {");
            stringBuilder.AppendLine("      \"DomainName\": \"BPUA\",");
            stringBuilder.AppendLine("      \"UseCaseName\": \"Account\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"SL\",");
            stringBuilder.AppendLine("      \"StateName\": \"WaitingForApplicationLoad\"");
            stringBuilder.AppendLine("    },");
            stringBuilder.AppendLine("    {");
            stringBuilder.AppendLine("      \"DomainName\": \"BPUA\",");
            stringBuilder.AppendLine("      \"UseCaseName\": \"Account\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"BL\"");
            stringBuilder.AppendLine("    },");
            stringBuilder.AppendLine("    {");
            stringBuilder.AppendLine("      \"DomainName\": \"BPUA\",");
            stringBuilder.AppendLine("      \"UseCaseName\": \"Account\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"DPL\"");
            stringBuilder.AppendLine("    },");
            stringBuilder.AppendLine("    {");
            stringBuilder.AppendLine("      \"DomainName\": \"BPUA\",");
            stringBuilder.AppendLine("      \"UseCaseName\": \"Account\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"DAL\"");
            stringBuilder.AppendLine("    }");
            stringBuilder.AppendLine("  ]");
            stringBuilder.AppendLine("}");

            string appSettingsJson = stringBuilder.ToString();

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuIdentifier bpuIdentifier = BPUA.Account.Contracts.SL.BpuIdentifiers.Initial;
            IBpuaService? locatedService = await BpuaApplication.GetBpuaServiceAsync(bpuIdentifier);
            BPUA.Account.SL.InitialStateHandler? initialStateHandler = locatedService as BPUA.Account.SL.InitialStateHandler;
            if (initialStateHandler == null)
            {
                Assert.Fail("State handler not found.");
            }

            BpuaApplication bpuaApplication = BpuaApplication.Instance;
            initialStateHandler.ServiceRequestEvent += bpuaApplication.RequestHandler_RequestServiceEvent;

            IDataSet requestTransitionContext = DataSetFactory.CreateDataSet();
            bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.SWITCHING_TO_ACCOUNT_REGISTRATION;
            requestTransitionContext.AddRequestMetadata(bpuIdentifier);
            requestTransitionContext.AddRequestMetadata(bpuIdentifier);

            IDataSet? responseTransitionContext = await initialStateHandler.HandleRequestAsync(requestTransitionContext);
            initialStateHandler.ServiceRequestEvent -= bpuaApplication.RequestHandler_RequestServiceEvent;


/*
            RouteTransitionContextEventArgs routeTransitionContextEventArgs = new RouteTransitionContextEventArgs(requestTransitionContext);
            ServiceRequestEventArgs serviceRequestEventArgs = new ServiceRequestEventArgs(routeTransitionContextEventArgs);
            
            await initialStateHandler.SwitchToAccountRegistration();
*/
        }
    }
}
