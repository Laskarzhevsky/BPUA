using BPUA.Framework.FA.Abstractions;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "LoggingIn" transition of the account use case in the business logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class LoggingInRequestHandler : BPUA.Framework.FA.BusinessLogic.BusinessLogicRequestHandler, IBpuService
    {
        #region Identification
        /// <summary>
        /// Gets the contract BPU identifier the handler implements
        /// </summary>
        public static IBpuIdentifier ServiceIdentifier
        {
            get
            {
                return BPUA.Account.Contracts.BL.BpuIdentifiers.LoggingIn;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public LoggingInRequestHandler() : base(KeyCompiler.CompileServiceKey(ServiceIdentifier))
        {
            AddTargetStateName(BPUA.Framework.FA.Abstractions.StateNames.INITIAL);
            AddTargetStateName(BPUA.Account.Contracts.StateNames.LOGGED_IN);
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
