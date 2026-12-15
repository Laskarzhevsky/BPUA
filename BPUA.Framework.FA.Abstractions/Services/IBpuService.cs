namespace BPUA.Framework.FA.Abstractions
{
    /// <summary>
    /// Marks a BPUA service as the implementation of one business process unit of a contract
    /// </summary>
    /// <remarks>The contract owns the BPU identifier: the service only points to it, for example BPUA.Account.Contracts.BL.BpuIdentifiers.Registering. The boot reads the identifier, checks that its domain, use case and application layer match the BpuaDomain, BpuaUseCase and BpuaApplicationLayer attributes of the service assembly, and registers the service under KeyCompiler.CompileServiceKey of the identifier. The service passes the same key to its base class, so the registry and the service cannot disagree.</remarks>
    public interface IBpuService
    {
        #region Properties
        /// <summary>
        /// Gets the contract BPU identifier the service implements
        /// </summary>
        static abstract IBpuIdentifier ServiceIdentifier
        {
            get;
        }
        #endregion
    }
}
