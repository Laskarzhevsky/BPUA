using BPUA.Framework.FA.Abstractions;


namespace BPUA.Account.SL
{
    /// <summary>
    /// Provides functionality of the state handler for "WaitingForPasswordChange" state of the account use case in the state logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class WaitingForPasswordChangeStateHandler : BPUA.Framework.FA.StateLogic.StateLogicStateHandler
    {
        #region Identification
        /// <summary>
        /// Gets service keys
        /// </summary>
        public static string ServiceKey
        {
            get
            {
                return KeyCompiler.CompileStateHandlerKey(BPUA.Account.Contracts.SL.BpuIdentifiers.WaitingForPasswordChange);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public WaitingForPasswordChangeStateHandler() : base(ServiceKey)
        {
        }
        #endregion
    }
}
