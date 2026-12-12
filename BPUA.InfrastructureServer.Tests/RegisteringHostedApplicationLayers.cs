using BPUA.Framework.NFA.Boot;
using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.Bridge.Orchestration;
using BPUA.Framework.Tests.Infrastructure;

using Xunit;

using System.Text;

namespace BPUA.InfrastructureServer.Tests
{
    public partial class InfrastructureServerTests
    {
        /// <summary>
        /// Tests the registration of hosted application layers.
        /// </summary>
        [Fact]
        public async Task RegisteringHostedApplicationLayers()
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
            stringBuilder.AppendLine("      \"UseCaseName\": \"InfrastructureServer\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"SL\"");
            //stringBuilder.AppendLine("      \"ApplicationLayerName\": \"SL\",");
            //stringBuilder.AppendLine("      \"StateName\": \"WaitingForApplicationLoad\",");
            //stringBuilder.AppendLine("      \"IsApplicationUseCaseLayer\": \"true\"");
            stringBuilder.AppendLine("    },");
            stringBuilder.AppendLine("    {");
            stringBuilder.AppendLine("      \"DomainName\": \"BPUA\",");
            stringBuilder.AppendLine("      \"UseCaseName\": \"InfrastructureServer\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"BL\"");
            stringBuilder.AppendLine("    },");
            stringBuilder.AppendLine("    {");
            stringBuilder.AppendLine("      \"DomainName\": \"BPUA\",");
            stringBuilder.AppendLine("      \"UseCaseName\": \"InfrastructureServer\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"DPL\"");
            stringBuilder.AppendLine("    },");
            stringBuilder.AppendLine("    {");
            stringBuilder.AppendLine("      \"DomainName\": \"BPUA\",");
            stringBuilder.AppendLine("      \"UseCaseName\": \"InfrastructureServer\",");
            stringBuilder.AppendLine("      \"ApplicationLayerName\": \"DAL\"");
            stringBuilder.AppendLine("    }");
            stringBuilder.AppendLine("  ]");
            stringBuilder.AppendLine("}");

            string appSettingsJson = stringBuilder.ToString();

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);

            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();
            await bootstrapper.BootBpuaPlatform(scope.RootPath);

            IBpuaApplication bpuaApplication = BPUA.Framework.FA.Abstractions.BpuaApplication.Instance;

            IEnumerable<HostedApplicationLayer> hostedApplicationLayers = bpuaApplication.ServiceRegistry.EnumerateObjectsByType<HostedApplicationLayer>();
            List<HostedApplicationLayer> hostedApplicationLayersList = new List<HostedApplicationLayer>(hostedApplicationLayers);
            Assert.Equal(4, hostedApplicationLayersList.Count);

            bool foundSL = false;
            bool foundBL = false;
            bool foundDPL = false;
            bool foundDAL = false;
            for (int i = 0; i < hostedApplicationLayersList.Count; i++)
            {
                HostedApplicationLayer hostedApplicationLayer = hostedApplicationLayersList[i];
                string? applicationLayerName = hostedApplicationLayer.ApplicationLayerName;
                switch (applicationLayerName)
                {
                    case ApplicationLayersNames.SL:
                        foundSL = true;
                        break;
                    case ApplicationLayersNames.BL:
                        foundBL = true;
                        break;
                    case ApplicationLayersNames.DPL:
                        foundDPL = true;
                        break;
                    case ApplicationLayersNames.DAL:
                        foundDAL = true;
                        break;
                    default:
                        Assert.Fail($"Unexpected application layer name: {applicationLayerName}");
                        break;
                }

                Assert.Equal("BPUA", hostedApplicationLayer.DomainName);
                Assert.Equal("InfrastructureServer", hostedApplicationLayer.UseCaseName);
                Assert.False(hostedApplicationLayer.IsApplicationUseCaseLayer);
            }

            Assert.True(foundSL);
            Assert.True(foundBL);
            Assert.True(foundDPL);
            Assert.True(foundDAL);
        }
    }
}
