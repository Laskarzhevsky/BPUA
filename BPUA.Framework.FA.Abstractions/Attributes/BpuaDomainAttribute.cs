using System;

namespace BPUA.Framework.FA.Abstractions
{
    /// <summary>
    /// Declares the BPUA domain of all business process units in an assembly
    /// </summary>
    /// <remarks>The assembly name stays a human and deployment name; this attribute supplies the runtime identity. The boot checks that every BPU service of the assembly implements a contract identifier of this domain.</remarks>
    [AttributeUsage(AttributeTargets.Assembly, AllowMultiple = false, Inherited = false)]
    public sealed class BpuaDomainAttribute : Attribute
    {
        #region Constructors
        /// <summary>
        /// Creates an instance by using domain name
        /// </summary>
        /// <param name="domainName">Domain name, for example DomainNames.BPUA</param>
        public BpuaDomainAttribute(string domainName)
        {
            DomainName = domainName;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets domain name
        /// </summary>
        public string DomainName
        {
            get;
        }
        #endregion
    }
}
