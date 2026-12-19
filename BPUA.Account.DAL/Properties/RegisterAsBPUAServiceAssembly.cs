using BPUA.Framework.FA.Abstractions;

[assembly: LoadBPUAAssembly]
[assembly: RegisterAsBpuaServiceAssembly]
[assembly: BpuaDomain(DomainNames.BPUA)]
[assembly: BpuaUseCase(BPUA.Account.Contracts.UseCaseName.ACCOUNT)]
[assembly: BpuaApplicationLayer(ApplicationLayersNames.DAL)]
