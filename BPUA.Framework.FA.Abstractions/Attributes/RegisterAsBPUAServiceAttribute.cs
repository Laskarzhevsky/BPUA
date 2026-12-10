using System;

namespace BPUA.Framework.FA.Abstractions
{
    /// <summary>
    /// Marks a class as BPUA service to be auto-registered with BPUA application
    /// </summary>
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class RegisterAsBpuaServiceAttribute : Attribute
    {
        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="serviceTypeKey">Service type key</param>
        public RegisterAsBpuaServiceAttribute(string? serviceTypeKey = null)
        {
            ServiceTypeKey = serviceTypeKey;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets service type key
        /// </summary>
        public string? ServiceTypeKey
        {
            get; set;
        }
        #endregion
    }
}
