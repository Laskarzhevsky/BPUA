using BPUA.Framework.FA.Abstractions;


namespace BPUA.Account.SL
{
    /// <summary>
    /// Provides functionality of the state handler for "Registered" state of the account use case in the state logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class RegisteredStateHandler : BPUA.Framework.FA.StateLogic.StateLogicStateHandler, IBpuService
    {
        #region Identification
        /// <summary>
        /// Gets the contract BPU identifier the handler implements
        /// </summary>
        public static IBpuIdentifier ServiceIdentifier
        {
            get
            {
                return BPUA.Account.Contracts.SL.BpuIdentifiers.Registered;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public RegisteredStateHandler() : base(KeyCompiler.CompileServiceKey(ServiceIdentifier))
        {
        }
        #endregion
    }
}
