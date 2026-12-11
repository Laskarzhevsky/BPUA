using BPUA.Framework.FA.Abstractions;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// Provides functionality of the transition handler for "Logging In" transition of the account use case in the business logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class LoggingInTransitionHandler : BPUA.Framework.FA.DataAccessLogic.DataAccessLogicRequestHandler
    {
        #region Identification
        /// <summary>
        /// Gets service key
        /// </summary>
        public static string ServiceKey
        {
            get
            {
                return KeyCompiler.CompileRequestHandlerKey(BPUA.Account.Contracts.DAL.RequestHandlers.BpuIdentifiers.LoggingIn);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public LoggingInTransitionHandler() : base(ServiceKey)
        {
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Processes request asynchronously
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            await LoggingIn();
        }
        #endregion
    }
}
