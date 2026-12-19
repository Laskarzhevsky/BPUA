using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.ProcessComponents;
using BPUA.Framework.FA.Validation;

namespace BPUA.Account.RequestRouteHandlers
{
    /// <summary>
    /// Provides ChangingPassword_SL request routing functionality
    /// </summary>
    [RegisterAsRequestRoute]
    public class ChangingPassword_SL : RequestRouteHandler
    {
        #region Identification
        /// <summary>
        /// Gets request route key
        /// </summary>
        public static string RequestRouteKey
        {
            get
            {
                return KeyCompiler.CompileRequestRouteKey(BPUA.Account.Contracts.SL.RequestNames.CHANGING_PASSWORD, BPUA.Account.Contracts.SL.BpuIdentifiers.WaitingForPasswordChange);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public ChangingPassword_SL() : base(RequestRouteKey)
        {
            TargetRequestHandlerBpuIdentifier = BPUA.Account.Contracts.BL.BpuIdentifiers.ChangingPassword;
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
