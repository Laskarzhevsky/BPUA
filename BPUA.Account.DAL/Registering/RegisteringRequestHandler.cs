using BPUA.Framework.FA.Abstractions;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "Registering" transition of the account use case in the data access logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class RegisteringRequestHandler : BPUA.Framework.FA.DataAccessLogic.DataAccessLogicRequestHandler
    {
        #region Identification
        /// <summary>
        /// Gets service key
        /// </summary>
        public static string ServiceKey
        {
            get
            {
                return KeyCompiler.CompileRequestHandlerKey(BPUA.Account.Contracts.DAL.BpuIdentifiers.Registering);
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
