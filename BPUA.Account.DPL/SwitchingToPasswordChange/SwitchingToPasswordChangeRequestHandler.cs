using BPUA.Framework.FA.Abstractions;

using System.Threading.Tasks;

namespace BPUA.Account.DPL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "SwitchingToPasswordChange" transition of the account use case in the data processing logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class SwitchingToPasswordChangeRequestHandler : BPUA.Framework.FA.DataProcessingLogic.DataProcessingLogicRequestHandler
    {
        #region Identification
        /// <summary>
        /// Gets service key
        /// </summary>
        public static string ServiceKey
        {
            get
            {
                return KeyCompiler.CompileRequestHandlerKey(BPUA.Account.Contracts.DPL.BpuIdentifiers.SwitchingToPasswordChange);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public SwitchingToPasswordChangeRequestHandler() : base(ServiceKey)
        {
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Processes request asynchronously
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            await SwitchingToPasswordChange();
        }
        #endregion
    }
}
