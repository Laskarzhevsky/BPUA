using BPUA.Framework.FA.Abstractions;


namespace BPUA.Account.SL
{
    /// <summary>
    /// Provides functionality of the state handler for "WaitingForPasswordReset" state of the account use case in the state logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class WaitingForPasswordResetStateHandler : BPUA.Framework.FA.StateLogic.StateLogicStateHandler
    {
        #region Identification
        /// <summary>
        /// Gets service keys
        /// </summary>
        public static string ServiceKey
        {
            get
            {
                return KeyCompiler.CompileStateHandlerKey(BPUA.Account.Contracts.SL.BpuIdentifiers.WaitingForPasswordReset);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public WaitingForPasswordResetStateHandler() : base(ServiceKey)
        {
        }
        #endregion
    }
}
