using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.ProcessComponents;
using BPUA.Framework.FA.Validation;
using BPUA.Account.Contracts;

namespace BPUA.Account.RequestRouteHandlers
{
    /// <summary>
    /// Provides SwitchingToPasswordReset_BL request routing functionality
    /// </summary>
    [RegisterAsRequestRoute]
    public class SwitchingToPasswordReset_BL : RequestRouteHandler
    {
        #region Identification
        /// <summary>
        /// Gets request route key
        /// </summary>
        public static string RequestRouteKey
        {
            get
            {
                return KeyCompiler.CompileRequestRouteKey(BPUA.Account.Contracts.TransitionsNames.SWITCHING_TO_PASSWORD_RESET, BPUA.Account.Contracts.BL.RequestHandlers.BpuIdentifiers.SwitchingToPasswordReset);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public SwitchingToPasswordReset_BL() : base(RequestRouteKey)
        {
            TargetRequestHandlerBpuIdentifier = BPUA.Account.Contracts.DPL.RequestHandlers.BpuIdentifiers.SwitchingToPasswordReset;
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Adds request data context validation rules
        /// </summary>
        protected override void AddRequestDataContextValidationRules()
        {
            RequestDataContextValidationRules.Add(new SkipDataSetValidation(typeof(IAccount).Name, ComponentIdentifier));
        }

        /// <summary>
        /// Adds response data context validation rules
        /// </summary>
        protected override void AddResponseDataContextValidationRules()
        {
        }
        #endregion
    }
}
