using BPUA.Framework.NFA.Boot;
using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.Bridge.Orchestration;

using BPUA.Framework.Tests.Infrastructure;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BPUA.Framework.NFA.BootTests
{
    /// <summary>
    /// Groups hosted application layer loading tests and resets the BpuaApplication singleton
    /// before and after each test so bootstrap state does not leak across batch execution.
    /// </summary>
    [TestClass]
    public partial class HRApplicationLayersLoadingTests
    {
        /// <summary>
        /// Before each test, resets the singleton.
        /// </summary>
        [TestInitialize]
        public void InitializeTest()
        {
            BPUATestApplicationResetter.ResetSingleton();
        }

        /// <summary>
        /// Performs test cleanup by resetting the singleton again.
        /// </summary>
        [TestCleanup]
        public void CleanupTest()
        {
            BPUATestApplicationResetter.ResetSingleton();
        }
    }
}
