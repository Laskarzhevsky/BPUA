using BPUA.Framework.NFA.Boot;
using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.Bridge.Orchestration;

using BPUA.Framework.Tests.Infrastructure;

using Xunit;

using System.Text;

namespace BPUA.Framework.NFA.BootTests
{
    public partial class HRApplicationLayersLoadingTests
    {
        [Fact]
        public async Task LoadHRApplicationAllLogicLayers
            ()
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
            stringBuilder.AppendLine("      \"DomainName\": \"HR\",");
            stringBuilder.AppendLine("      \"UseCaseName\": \"Application\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"SL\",");
            stringBuilder.AppendLine("      \"StateName\": \"WaitingForApplicationLoad\"");
            stringBuilder.AppendLine("    },");
            stringBuilder.AppendLine("    {");
            stringBuilder.AppendLine("      \"DomainName\": \"HR\",");
            stringBuilder.AppendLine("      \"UseCaseName\": \"Application\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"BL\"");
            stringBuilder.AppendLine("    },");
            stringBuilder.AppendLine("    {");
            stringBuilder.AppendLine("      \"DomainName\": \"HR\",");
            stringBuilder.AppendLine("      \"UseCaseName\": \"Application\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"DPL\"");
            stringBuilder.AppendLine("    },");
            stringBuilder.AppendLine("    {");
            stringBuilder.AppendLine("      \"DomainName\": \"HR\",");
            stringBuilder.AppendLine("      \"UseCaseName\": \"Application\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"DAL\"");
            stringBuilder.AppendLine("    }");
            stringBuilder.AppendLine("  ]");
            stringBuilder.AppendLine("}");

            string appSettingsJson = stringBuilder.ToString();

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication bpuaApplication = BpuaApplication.Instance;
            object? value = null;
            Assert.True(bpuaApplication.ServiceRegistry.TryGetRegisteredObject("HR_Application_SL", out value));
            HostedApplicationLayer? hostedApplicationLayer = value as HostedApplicationLayer;
            Assert.NotNull(hostedApplicationLayer);

            Assert.True(bpuaApplication.ServiceRegistry.TryGetRegisteredObject("HR_Application_BL", out value));
            hostedApplicationLayer = value as HostedApplicationLayer;
            Assert.NotNull(hostedApplicationLayer);

            Assert.True(bpuaApplication.ServiceRegistry.TryGetRegisteredObject("HR_Application_DPL", out value));
            hostedApplicationLayer = value as HostedApplicationLayer;
            Assert.NotNull(hostedApplicationLayer);

            Assert.True(bpuaApplication.ServiceRegistry.TryGetRegisteredObject("HR_Application_DAL", out value));
            hostedApplicationLayer = value as HostedApplicationLayer;
            Assert.NotNull(hostedApplicationLayer);
        }
    }
}
