using BPUA.Framework.FA.Abstractions;

using System.Threading.Tasks;

namespace BPUA.Account.DPL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "Registering" transition of the account use case in the data processing logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class RegisteringRequestHandler : BPUA.Framework.FA.DataProcessingLogic.DataProcessingLogicRequestHandler
    {
        #region Identification
        /// <summary>
        /// Gets service key
        /// </summary>
        public static string ServiceKey
        {
            get
            {
                return KeyCompiler.CompileRequestHandlerKey(BPUA.Account.Contracts.DPL.BpuIdentifiers.Registering);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public RegisteringRequestHandler() : base(ServiceKey)
        {
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Processes request asynchronously
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            await Registering();
        }
        #endregion
    }
}
