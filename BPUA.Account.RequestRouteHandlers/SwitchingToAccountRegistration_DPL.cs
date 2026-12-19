using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.ProcessComponents;
using BPUA.Framework.FA.Validation;

namespace BPUA.Account.RequestRouteHandlers
{
    /// <summary>
    /// Provides SwitchingToAccountRegistration_DPL request routing functionality
    /// </summary>
    [RegisterAsRequestRoute]
    public class SwitchingToAccountRegistration_DPL : RequestRouteHandler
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
        /// Adds request data context validation rules
        /// </summary>
        protected override void AddRequestDataContextValidationRules()
        {
            RequestDataContextValidationRules.Add(new SkipDataSetValidation());
        }

        /// <summary>
        /// Adds response data context validation rules
        /// </summary>
        protected override void AddResponseDataContextValidationRules()
        {
            ResponseDataContextValidationRules.Add(new SkipDataSetValidation());
        }
        #endregion
    }
}
