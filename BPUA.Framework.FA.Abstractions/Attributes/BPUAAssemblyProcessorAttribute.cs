using System;

namespace BPUA.Framework.FA.Abstractions
{
    /// <summary>
    /// Marks class as BPUA assembly processor.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class BPUAAssemblyProcessorAttribute : Attribute
    {
    }
}
