using BPUA.Framework.FA.Abstractions;

using System.Threading.Tasks;

namespace BPUA.Account.DAL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "SwitchingToPasswordChange" transition of the account use case in the data access logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class SwitchingToPasswordChangeRequestHandler : BPUA.Framework.FA.DataAccessLogic.DataAccessLogicRequestHandler, IBpuService
    {
        #region Identification
        /// <summary>
        /// Gets the contract BPU identifier the handler implements
        /// </summary>
        public static IBpuIdentifier ServiceIdentifier
        {
            get
            {
                return BPUA.Account.Contracts.DAL.BpuIdentifiers.SwitchingToPasswordChange;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public SwitchingToPasswordChangeRequestHandler() : base(KeyCompiler.CompileServiceKey(ServiceIdentifier))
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
