using BPUA.Framework.FA.Abstractions;

using System.Threading.Tasks;


namespace BPUA.Account.SL
{
    /// <summary>
    /// Provides functionality of the state handler for "Initial" state of the account use case in the state logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class InitialStateHandler : BPUA.Framework.FA.StateLogic.StateLogicStateHandler
    {
        #region Identification
        /// <summary>
        /// Gets service keys
        /// </summary>
        public static string ServiceKey
        {
            get
            {
                return KeyCompiler.CompileStateHandlerKey(BPUA.Account.Contracts.SL.BpuIdentifiers.Initial);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public InitialStateHandler() : base(ServiceKey)
        {
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Switches to account registration
        /// </summary>
        public async Task SwitchToAccountRegistration()
        {
            await SwitchingToAccountRegistration();
        }
        #endregion
    }
}
