using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.ProcessComponents;
using BPUA.Framework.FA.Validation;

namespace BPUA.Account.RequestRouteHandlers
{
    /// <summary>
    /// Provides SwitchingToPasswordReset_SL request routing functionality
    /// </summary>
    [RegisterAsRequestRoute]
    public class SwitchingToPasswordReset_SL : RequestRouteHandler
    {
        #region Identification
        /// <summary>
        /// Gets request route key
        /// </summary>
        public static string RequestRouteKey
        {
            get
            {
                return KeyCompiler.CompileRequestRouteKey(BPUA.Account.Contracts.SL.RequestNames.SWITCHING_TO_PASSWORD_RESET, BPUA.Account.Contracts.SL.BpuIdentifiers.Initial);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public SwitchingToPasswordReset_SL() : base(RequestRouteKey)
        {
            TargetRequestHandlerBpuIdentifier = BPUA.Account.Contracts.BL.BpuIdentifiers.SwitchingToPasswordReset;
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
