using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.ProcessComponents;
using BPUA.Framework.FA.Validation;

namespace BPUA.Account.RequestRouteHandlers
{
    /// <summary>
    /// Provides Registering_DPL request routing functionality
    /// </summary>
    [RegisterAsRequestRoute]
    public class Registering_DPL : RequestRouteHandler
    {
        #region Identification
        /// <summary>
        /// Gets request route key
        /// </summary>
        public static string RequestRouteKey
        {
            get
            {
                return KeyCompiler.CompileRequestRouteKey(BPUA.Account.Contracts.DPL.RequestNames.REGISTERING, BPUA.Account.Contracts.DPL.BpuIdentifiers.Registering);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public Registering_DPL() : base(RequestRouteKey)
        {
            TargetRequestHandlerBpuIdentifier = BPUA.Account.Contracts.DAL.BpuIdentifiers.Registering;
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
