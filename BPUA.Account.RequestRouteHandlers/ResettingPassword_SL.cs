using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.ProcessComponents;
using BPUA.Framework.FA.Validation;
using BPUA.Account.Contracts;

namespace BPUA.Account.RequestRouteHandlers
{
    /// <summary>
    /// Provides ResettingPassword_SL request routing functionality
    /// </summary>
    [RegisterAsRequestRoute]
    public class ResettingPassword_SL : RequestRouteHandler
    {
        #region Identification
        /// <summary>
        /// Gets request route key
        /// </summary>
        public static string RequestRouteKey
        {
            get
            {
                return KeyCompiler.CompileRequestRouteKey(BPUA.Account.Contracts.TransitionsNames.RESETTING_PASSWORD, BPUA.Account.Contracts.SL.StateHandlers.BpuIdentifiers.WaitingForPasswordReset);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public ResettingPassword_SL() : base(RequestRouteKey)
        {
            TargetRequestHandlerBpuIdentifier = BPUA.Account.Contracts.BL.RequestHandlers.BpuIdentifiers.ResettingPassword;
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
