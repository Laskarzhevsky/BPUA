using BPUA.Framework.FA.Abstractions;

// The test assembly declares the identity of a business logic assembly of the Account use case, so that the
// ServiceIdentifierResolver tests can check matching and mismatching contract identifiers.
[assembly: BpuaDomain(DomainNames.BPUA)]
[assembly: BpuaUseCase(BPUA.Account.Contracts.UseCaseName.ACCOUNT)]
[assembly: BpuaApplicationLayer(ApplicationLayersNames.BL)]
