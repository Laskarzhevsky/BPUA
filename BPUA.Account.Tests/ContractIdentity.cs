using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.NFA.Boot;

using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace BPUA.Account.Tests
{
    public partial class AccountTests
    {
        [TestMethod]
        public void StateHandlerImplementsContractIdentifier()
        {
            IBpuIdentifier bpuIdentifier = ServiceIdentifierResolver.GetServiceIdentifier(typeof(BPUA.Account.SL.InitialStateHandler));
            string? serviceKey = ServiceIdentifierResolver.TryToResolveServiceKey(typeof(BPUA.Account.SL.InitialStateHandler));

            Assert.AreEqual(KeyCompiler.CompileStateHandlerKey(BPUA.Account.Contracts.SL.BpuIdentifiers.Initial), serviceKey);
            Assert.AreEqual(BPUA.Account.Contracts.UseCaseName.ACCOUNT, bpuIdentifier.UseCaseName);
            Assert.AreEqual(ApplicationLayersNames.SL, bpuIdentifier.ApplicationLayerName);
            Assert.AreEqual(ServiceIdentifierResolver.GetApplicationLayerName(typeof(BPUA.Account.SL.InitialStateHandler).Assembly), bpuIdentifier.ApplicationLayerName);
        }
    }
}
