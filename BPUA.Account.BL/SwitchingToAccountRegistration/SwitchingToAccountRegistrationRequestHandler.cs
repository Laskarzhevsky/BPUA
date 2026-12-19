using BPUA.Framework.FA.Abstractions;

using System.Threading.Tasks;

namespace BPUA.Account.BL
{
    /// <summary>
    /// Provides functionality of the transition handler for the "SwitchingToAccountRegistration" transition of the account use case in the business logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class SwitchingToAccountRegistrationRequestHandler : BPUA.Framework.FA.BusinessLogic.BusinessLogicRequestHandler, IBpuService
    {
        #region Identification
        /// <summary>
        /// Gets the contract BPU identifier the handler implements
        /// </summary>
        public static IBpuIdentifier ServiceIdentifier
        {
            get
            {
                return BPUA.Account.Contracts.BL.BpuIdentifiers.SwitchingToAccountRegistration;
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public SwitchingToAccountRegistrationRequestHandler() : base(KeyCompiler.CompileServiceKey(ServiceIdentifier))
        {
            AddTargetStateName(BPUA.Account.Contracts.StateNames.WAITING_FOR_ACCOUNT_REGISTRATION);
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Processes request asynchronously
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            await SwitchingToAccountRegistration();
        }
        #endregion
    }
}
