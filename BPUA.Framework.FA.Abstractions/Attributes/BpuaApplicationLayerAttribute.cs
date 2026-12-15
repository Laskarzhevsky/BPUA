using System;

namespace BPUA.Framework.FA.Abstractions
{
    /// <summary>
    /// Declares the application layer of all business process units in an assembly
    /// </summary>
    /// <remarks>The boot checks that every BPU service of the assembly implements a contract identifier of this layer, so a business logic assembly cannot register a data access handler, for example.</remarks>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
    public sealed class BpuaApplicationLayerAttribute : Attribute
    {
        #region Constructors
        /// <summary>
        /// Creates an instance by using application layer name
        /// </summary>
        /// <param name="applicationLayerName">Application layer name, one of ApplicationLayersNames</param>
        public BpuaApplicationLayerAttribute(string applicationLayerName)
        {
            ApplicationLayerName = applicationLayerName;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets application layer name
        /// </summary>
        public string ApplicationLayerName
        {
            get;
        }
        #endregion
    }
}
