using System.Reflection;

using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.Abstractions;

namespace BPUA.Framework.NFA.Boot
{
    /// <summary>
    /// Processes assembly decorated by RegisterAsBpuaServiceAssemblyAttribute
    /// Marks the assembly as processed by the service-assembly registration pipeline.
    /// </summary>
    public partial class BpuaServiceAssemblyProcessor
    {
        #region Methods
        /// <summary>
        /// Gets flag indicating whether processor can process loaded assembly
        /// </summary>
        /// <param name="loadedAssembly">Loaded assembly</param>
        /// <param name="serviceRegistry">Service registry</param>
        bool NotProcessed(Assembly loadedAssembly, IServiceRegistry serviceRegistry)
        {
            return serviceRegistry.TryMarkAssemblyFacet(loadedAssembly.FullName!, AssemblyFacet.Services);
        }
        #endregion
    }
}
