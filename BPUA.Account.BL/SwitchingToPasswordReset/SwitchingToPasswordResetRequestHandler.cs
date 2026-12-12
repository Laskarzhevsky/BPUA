using BPUA.Framework.FA.Abstractions;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// Provides functionality of the transition handler for  the "SwitchingToPasswordReset" transition of the account use case in the business logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class SwitchingToPasswordResetRequestHandler : BPUA.Framework.FA.BusinessLogic.BusinessLogicRequestHandler
    {
        #region Identification
        /// <summary>
        /// Gets service key
        /// </summary>
        public static string ServiceKey
        {
            get
            {
                return KeyCompiler.CompileRequestHandlerKey(BPUA.Account.Contracts.BL.BpuIdentifiers.SwitchingToPasswordReset);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public SwitchingToPasswordResetRequestHandler() : base(ServiceKey)
        {
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Processes request asynchronously
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            await SwitchingToPasswordReset();
        }
        #endregion
    }
}
