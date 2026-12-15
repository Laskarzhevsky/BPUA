using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.NFA.Boot;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;

namespace BPUA.Framework.NFA.BootTests
{
    /// <summary>
    /// Tests the boot check of contract-owned BPU identifiers against the BpuaDomain, BpuaUseCase and BpuaApplicationLayer
    /// attributes of the service assembly. The test assembly declares BPUA, Account and BL.
    /// </summary>
    [TestClass]
    public class ServiceIdentifierResolverTests
    {
        #region Tests
        [TestMethod]
        public void Resolves_Request_Handler_Key_From_Contract_Identifier()
        {
            string? serviceKey = ServiceIdentifierResolver.TryToResolveServiceKey(typeof(MatchingRequestHandler));

            Assert.AreEqual("BPUA_Account_BL__Registering", serviceKey);
        }

        [TestMethod]
        public void Resolves_State_Handler_Key_When_Identifier_Has_No_Transition()
        {
            string? serviceKey = ServiceIdentifierResolver.TryToResolveServiceKey(typeof(MatchingStateHandler));

            Assert.AreEqual("BPUA_Account_BL_Initial", serviceKey);
        }

        [TestMethod]
        public void Returns_Null_For_Service_Without_Contract_Identifier()
        {
            string? serviceKey = ServiceIdentifierResolver.TryToResolveServiceKey(typeof(ServiceWithoutIdentifier));

            Assert.IsNull(serviceKey);
        }

        [TestMethod]
        public void Throws_When_Identifier_Belongs_To_Another_Application_Layer()
        {
            InvalidOperationException exception = Assert.ThrowsExactly<InvalidOperationException>(delegate
            {
                ServiceIdentifierResolver.GetServiceIdentifier(typeof(DataAccessHandlerInBusinessLogicAssembly));
            });

            StringAssert.Contains(exception.Message, "application layer 'DAL'");
            StringAssert.Contains(exception.Message, "declares the application layer 'BL'");
        }

        [TestMethod]
        public void Throws_When_Identifier_Belongs_To_Another_Use_Case()
        {
            InvalidOperationException exception = Assert.ThrowsExactly<InvalidOperationException>(delegate
            {
                ServiceIdentifierResolver.GetServiceIdentifier(typeof(HandlerOfAnotherUseCase));
            });

            StringAssert.Contains(exception.Message, "use case 'Payroll'");
            StringAssert.Contains(exception.Message, "declares the use case 'Account'");
        }

        [TestMethod]
        public void Throws_When_Identifier_Belongs_To_Another_Domain()
        {
            InvalidOperationException exception = Assert.ThrowsExactly<InvalidOperationException>(delegate
            {
                ServiceIdentifierResolver.GetServiceIdentifier(typeof(HandlerOfAnotherDomain));
            });

            StringAssert.Contains(exception.Message, "domain 'HR'");
        }
        #endregion

        #region Test Services
        /// <summary>
        /// Creates a BPU identifier
        /// </summary>
        /// <param name="domainName">Domain name</param>
        /// <param name="useCaseName">Use case name</param>
        /// <param name="applicationLayerName">Application layer name</param>
        /// <param name="stateName">State name</param>
        /// <param name="transitionName">Transition name</param>
        /// <returns>BPU identifier</returns>
        static IBpuIdentifier CreateIdentifier(string domainName, string useCaseName, string applicationLayerName, string? stateName, string? transitionName)
        {
            return new BpuIdentifier(domainName, useCaseName, applicationLayerName, stateName, transitionName);
        }

        class MatchingRequestHandler : IBpuService
        {
            public static IBpuIdentifier ServiceIdentifier
            {
                get
                {
                    return CreateIdentifier(DomainNames.BPUA, "Account", ApplicationLayersNames.BL, null, "Registering");
                }
            }
        }

        class MatchingStateHandler : IBpuService
        {
            public static IBpuIdentifier ServiceIdentifier
            {
                get
                {
                    return CreateIdentifier(DomainNames.BPUA, "Account", ApplicationLayersNames.BL, "Initial", null);
                }
            }
        }

        class ServiceWithoutIdentifier
        {
        }

        class DataAccessHandlerInBusinessLogicAssembly : IBpuService
        {
            public static IBpuIdentifier ServiceIdentifier
            {
                get
                {
                    return CreateIdentifier(DomainNames.BPUA, "Account", ApplicationLayersNames.DAL, null, "Registering");
                }
            }
        }

        class HandlerOfAnotherUseCase : IBpuService
        {
            public static IBpuIdentifier ServiceIdentifier
            {
                get
                {
                    return CreateIdentifier(DomainNames.BPUA, "Payroll", ApplicationLayersNames.BL, null, "Registering");
                }
            }
        }

        class HandlerOfAnotherDomain : IBpuService
        {
            public static IBpuIdentifier ServiceIdentifier
            {
                get
                {
                    return CreateIdentifier("HR", "Account", ApplicationLayersNames.BL, null, "Registering");
                }
            }
        }
        #endregion
    }
}
