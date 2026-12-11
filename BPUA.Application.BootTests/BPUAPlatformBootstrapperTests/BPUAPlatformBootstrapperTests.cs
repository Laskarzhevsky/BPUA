using BPUA.Framework.NFA.Boot;
using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.Bridge.Orchestration;

using BPUA.Framework.Tests.Infrastructure;

using Xunit;

namespace BPUA.Framework.NFA.BootTests
{
    /// <summary>
    /// Groups bootstrapper tests that verify how <c>BpuaPlatformBootstrapper</c>
    /// loads configuration, calculates plugin paths, initializes the singleton application,
    /// and registers the minimal services required for the BPUA platform to start.
    /// </summary>
    public partial class BpuaPlatformBootstrapperTests : IDisposable
    {
        /// <summary>
        /// Creates a new test instance and resets the <c>BpuaApplication</c> singleton first.
        /// This keeps every test isolated so that registrations performed by one bootstrap run
        /// do not leak into the next test and produce false positives or hidden coupling.
        /// </summary>
        public BpuaPlatformBootstrapperTests()
        {
            BPUATestApplicationResetter.ResetSingleton();
        }

        /// <summary>
        /// Performs test cleanup by resetting the <c>BpuaApplication</c> singleton again.
        /// The bootstrapper initializes global runtime state, so explicit teardown is required
        /// to keep the test suite deterministic and safe for repeated execution.
        /// </summary>
        public void Dispose()
        {
            BPUATestApplicationResetter.ResetSingleton();
        }
    }
}
