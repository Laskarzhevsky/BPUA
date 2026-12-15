using System;

namespace BPUA.Framework.FA.Abstractions
{
    /// <summary>
    /// Declares the use case of all business process units in an assembly
    /// </summary>
    /// <remarks>A use case is closed: its state logic, business logic and data access logic serve only that use case. The boot checks that every BPU service of the assembly implements a contract identifier of this use case, so an assembly cannot implement a business process unit of another use case.</remarks>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
    public sealed class BpuaUseCaseAttribute : Attribute
    {
        #region Constructors
        /// <summary>
        /// Creates an instance by using use case name
        /// </summary>
        /// <param name="useCaseName">Use case name, for example UseCaseName.ACCOUNT</param>
        public BpuaUseCaseAttribute(string useCaseName)
        {
            UseCaseName = useCaseName;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets use case name
        /// </summary>
        public string UseCaseName
        {
            get;
        }
        #endregion
    }
}
