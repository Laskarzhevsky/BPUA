using BPUA.Framework.FA.Abstractions;


namespace BPUA.Account.SL
{
    /// <summary>
    /// Provides functionality of the state handler for "WaitingForAccountRegistration" state of the account use case in the state logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class WaitingForAccountRegistrationStateHandler : BPUA.Framework.FA.StateLogic.StateLogicStateHandler, IBpuService
    {
        #region Identification
        /// <summary>
        /// Gets the contract BPU identifier the handler implements
        /// </summary>
        public static IBpuIdentifier ServiceIdentifier
        {
            get
            {
                return BPUA.Account.Contracts.SL.BpuIdentifiers.WaitingForAccountRegistration;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public WaitingForAccountRegistrationStateHandler() : base(KeyCompiler.CompileServiceKey(ServiceIdentifier))
        {
        }
        #endregion
    }
}
