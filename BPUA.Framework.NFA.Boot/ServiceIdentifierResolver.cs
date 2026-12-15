using System;
using System.Reflection;

using BPUA.Framework.FA.Abstractions;

namespace BPUA.Framework.NFA.Boot
{
    /// <summary>
    /// Provides service identifier resolver functionality: reads the contract BPU identifier of a BPU service and checks it against the attributes of the service assembly
    /// </summary>
    public static class ServiceIdentifierResolver
    {
        #region Fields
        /// <summary>
        /// The name of the static property through which a service points to its contract BPU identifier
        /// </summary>
        const string ServiceIdentifierPropertyName = "ServiceIdentifier";
        #endregion

        #region Public Methods
        /// <summary>
        /// Gets the contract BPU identifier of a BPU service and checks that its domain, use case and application layer match the attributes of the service assembly
        /// </summary>
        /// <param name="type">Service type, which must implement IBpuService</param>
        /// <returns>Contract BPU identifier</returns>
        public static IBpuIdentifier GetServiceIdentifier(Type type)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            if (!typeof(IBpuService).IsAssignableFrom(type))
            {
                throw new InvalidOperationException($"Service {type.FullName} does not implement IBpuService; it must point to its contract BPU identifier.");
            }

            PropertyInfo? propertyInfo = type.GetProperty(ServiceIdentifierPropertyName, BindingFlags.Public | BindingFlags.Static);
            if (propertyInfo == null)
            {
                throw new InvalidOperationException($"Service {type.FullName} has no public static {ServiceIdentifierPropertyName} property.");
            }

            IBpuIdentifier? bpuIdentifier = propertyInfo.GetValue(null) as IBpuIdentifier;
            if (bpuIdentifier == null)
            {
                throw new InvalidOperationException($"Service {type.FullName} returns no {ServiceIdentifierPropertyName}.");
            }

            Assembly assembly = type.Assembly;
            CheckName(type, bpuIdentifier, "domain", bpuIdentifier.DomainName, GetDomainName(assembly));
            CheckName(type, bpuIdentifier, "use case", bpuIdentifier.UseCaseName, GetUseCaseName(assembly));
            CheckName(type, bpuIdentifier, "application layer", bpuIdentifier.ApplicationLayerName, GetApplicationLayerName(assembly));

            return bpuIdentifier;
        }

        /// <summary>
        /// Tries to resolve the service key of a BPU service from its contract BPU identifier
        /// </summary>
        /// <param name="type">Service type</param>
        /// <returns>Service key, or null when the type does not implement IBpuService</returns>
        public static string? TryToResolveServiceKey(Type type)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            if (!typeof(IBpuService).IsAssignableFrom(type))
            {
                return null;
            }

            IBpuIdentifier bpuIdentifier = GetServiceIdentifier(type);
            return KeyCompiler.CompileServiceKey(bpuIdentifier);
        }

        /// <summary>
        /// Gets the domain name declared by an assembly
        /// </summary>
        /// <param name="assembly">Assembly</param>
        /// <returns>Domain name</returns>
        public static string GetDomainName(Assembly assembly)
        {
            BpuaDomainAttribute? attribute = assembly.GetCustomAttribute<BpuaDomainAttribute>();
            if (attribute == null || string.IsNullOrWhiteSpace(attribute.DomainName))
            {
                throw new InvalidOperationException($"Assembly {assembly.GetName().Name} is missing BpuaDomainAttribute.");
            }

            return attribute.DomainName;
        }

        /// <summary>
        /// Gets the use case name declared by an assembly
        /// </summary>
        /// <param name="assembly">Assembly</param>
        /// <returns>Use case name</returns>
        public static string GetUseCaseName(Assembly assembly)
        {
            BpuaUseCaseAttribute? attribute = assembly.GetCustomAttribute<BpuaUseCaseAttribute>();
            if (attribute == null || string.IsNullOrWhiteSpace(attribute.UseCaseName))
            {
                throw new InvalidOperationException($"Assembly {assembly.GetName().Name} is missing BpuaUseCaseAttribute.");
            }

            return attribute.UseCaseName;
        }

        /// <summary>
        /// Gets the application layer name declared by an assembly
        /// </summary>
        /// <param name="assembly">Assembly</param>
        /// <returns>Application layer name</returns>
        public static string GetApplicationLayerName(Assembly assembly)
        {
            BpuaApplicationLayerAttribute? attribute = assembly.GetCustomAttribute<BpuaApplicationLayerAttribute>();
            if (attribute == null || string.IsNullOrWhiteSpace(attribute.ApplicationLayerName))
            {
                throw new InvalidOperationException($"Assembly {assembly.GetName().Name} is missing BpuaApplicationLayerAttribute.");
            }

            return attribute.ApplicationLayerName;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Checks that a part of the contract BPU identifier matches the value declared by the service assembly
        /// </summary>
        /// <param name="type">Service type</param>
        /// <param name="bpuIdentifier">Contract BPU identifier</param>
        /// <param name="partName">Name of the identifier part, used in the message</param>
        /// <param name="identifierValue">Value of the identifier part</param>
        /// <param name="assemblyValue">Value declared by the service assembly</param>
        static void CheckName(Type type, IBpuIdentifier bpuIdentifier, string partName, string? identifierValue, string assemblyValue)
        {
            if (!string.Equals(identifierValue, assemblyValue, StringComparison.Ordinal))
            {
                throw new InvalidOperationException($"Service {type.FullName} implements {bpuIdentifier}, which belongs to the {partName} '{identifierValue}', but its assembly declares the {partName} '{assemblyValue}'.");
            }
        }
        #endregion
    }
}
