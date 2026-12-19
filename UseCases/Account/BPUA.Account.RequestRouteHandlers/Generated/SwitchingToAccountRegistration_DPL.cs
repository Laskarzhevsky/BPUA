using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.ProcessComponents;
using BPUA.Framework.FA.Validation;

namespace BPUA.Account.RequestRouteHandlers
{
    /// <summary>
    /// Provides SwitchingToAccountRegistration_DPL request routing functionality
    /// </summary>
    [RegisterAsRequestRoute]
    public partial class SwitchingToAccountRegistration_DPL : RequestRouteHandler
    {
        #region Identification
        /// <summary>
        /// Gets request route key
        /// </summary>
        public static string RequestRouteKey
        {
            get
            {
                return KeyCompiler.CompileRequestRouteKey(BPUA.Account.Contracts.DPL.RequestNames.SWITCHING_TO_ACCOUNT_REGISTRATION, BPUA.Account.Contracts.DPL.BpuIdentifiers.SwitchingToAccountRegistration);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public SwitchingToAccountRegistration_DPL() : base(RequestRouteKey)
        {
            TargetRequestHandlerBpuIdentifier = BPUA.Account.Contracts.DAL.BpuIdentifiers.SwitchingToAccountRegistration;
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Adds request data context validation rules: the manually added ones, otherwise no validation
        /// </summary>
        protected override void AddRequestDataContextValidationRules()
        {
            AddManuallyAddedRequestDataContextValidationRules();
            if (RequestDataContextValidationRules.Count == 0)
            {
                RequestDataContextValidationRules.Add(new SkipDataSetValidation());
            }
        }

        /// <summary>
        /// Adds response data context validation rules: the manually added ones, otherwise no validation
        /// </summary>
        protected override void AddResponseDataContextValidationRules()
        {
            AddManuallyAddedResponseDataContextValidationRules();
            if (ResponseDataContextValidationRules.Count == 0)
            {
                ResponseDataContextValidationRules.Add(new SkipDataSetValidation());
            }
        }
        #endregion

        #region Partial Methods
        /// <summary>
        /// Adds the request data context validation rules of the route; implemented, when needed, in a part of the class in the ManuallyAdded folder
        /// </summary>
        partial void AddManuallyAddedRequestDataContextValidationRules();

        /// <summary>
        /// Adds the response data context validation rules of the route; implemented, when needed, in a part of the class in the ManuallyAdded folder
        /// </summary>
        partial void AddManuallyAddedResponseDataContextValidationRules();
        #endregion
    }
}
