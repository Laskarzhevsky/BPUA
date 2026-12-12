using BPUA.Framework.Tests.Infrastructure;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BPUA.InfrastructureServer.Tests
{
    /// <summary>
    /// Isolates each infrastructure-server test from shared application runtime state.
    /// This namespace must match the partial class containing the test methods.
    /// </summary>
    [TestClass]
    public partial class InfrastructureServerTests
    {
        [TestInitialize]
        public void InitializeTest()
        {
            BPUATestApplicationResetter.ResetSingleton();
        }

        [TestCleanup]
        public void CleanupTest()
        {
            BPUATestApplicationResetter.ResetSingleton();
        }
    }
}
