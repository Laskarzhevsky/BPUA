using BPUA.Framework.NFA.Boot;
using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.Bridge.Orchestration;

using BPUA.Framework.Tests.Infrastructure;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BPUA.Framework.NFA.BootTests
{
    /// <summary>
    /// Groups bootstrapper tests that verify how <c>BpuaPlatformBootstrapper</c>
    /// loads configuration, calculates plugin paths, initializes the singleton application,
    /// and registers the minimal services required for the BPUA platform to start.
    /// </summary>
    [TestClass]
    public partial class BpuaPlatformBootstrapperTests
    {
        /// <summary>
        /// Before each test, resets the <c>BpuaApplication</c> singleton.
        /// This keeps every test isolated so that registrations performed by one bootstrap run
        /// do not leak into the next test and produce false positives or hidden coupling.
        /// </summary>
        [TestInitialize]
        public void InitializeTest()
        {
            BPUATestApplicationResetter.ResetSingleton();
        }

        /// <summary>
        /// Performs test cleanup by resetting the <c>BpuaApplication</c> singleton again.
        /// The bootstrapper initializes global runtime state, so explicit teardown is required
        /// to keep the test suite deterministic and safe for repeated execution.
        /// </summary>
        [TestCleanup]
        public void CleanupTest()
        {
            BPUATestApplicationResetter.ResetSingleton();
        }
    }
}
