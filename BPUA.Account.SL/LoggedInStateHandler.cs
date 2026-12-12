using BPUA.Framework.FA.Abstractions;


namespace BPUA.Account.SL
{
    /// <summary>
    /// Provides functionality of the state handler for "LoggedIn" state of the account use case in the state logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class LoggedInStateHandler : BPUA.Framework.FA.StateLogic.StateLogicStateHandler
    {
        #region Identification
        /// <summary>
        /// Gets service keys
        /// </summary>
        public static string ServiceKey
        {
            get
            {
                return KeyCompiler.CompileStateHandlerKey(BPUA.Account.Contracts.SL.BpuIdentifiers.LoggedIn);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public LoggedInStateHandler() : base(ServiceKey)
        {
        }
        #endregion
    }
}
