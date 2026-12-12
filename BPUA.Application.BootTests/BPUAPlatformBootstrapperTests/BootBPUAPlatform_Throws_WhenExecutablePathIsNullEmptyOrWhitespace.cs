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
        /// Verifies that the bootstrapper rejects a missing or blank executable-root argument.
        /// The path supplied by the host is part of the bootstrap contract because production
        /// plugin resolution is based on it and because accepting an empty value would hide
        /// a host-startup bug until a later and less understandable failure point.
        /// </summary>
        /// <param name="pathToFolderWithExecutableFile">Invalid executable-root value under test.</param>
        [TestMethod]
        [DataRow(null)]
        [DataRow("")]
        [DataRow("   ")]
        public async Task BootBPUAPlatform_Throws_WhenExecutablePathIsNullEmptyOrWhitespace(string? pathToFolderWithExecutableFile)
        {
            string appSettingsJson = "{ \"HostUrl\": \"http://localhost:5075\", \"PluginFolder\": \"Plugins\" }";

            using TestBootstrapEnvironmentScope scope = new TestBootstrapEnvironmentScope(appSettingsJson);
            BpuaPlatformBootstrapper bootstrapper = new BpuaPlatformBootstrapper();

            await Assert.ThrowsAsync<ArgumentException>(async () =>
            {
                await bootstrapper.BootBpuaPlatform(pathToFolderWithExecutableFile!);
            });
        }
    }
}
