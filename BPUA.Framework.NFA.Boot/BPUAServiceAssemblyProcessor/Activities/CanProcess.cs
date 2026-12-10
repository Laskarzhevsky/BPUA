using System.Reflection;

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
        bool CanProcess(Assembly loadedAssembly)
        {
            return loadedAssembly.IsDefined(typeof(RegisterAsBpuaServiceAssemblyAttribute), inherit: false);
        }
        #endregion
    }
}
