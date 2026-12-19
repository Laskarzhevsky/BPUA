using BPUA.Framework.FA.Abstractions;

namespace BPUA.Account.Contracts.DPL
{
    /// <summary>
    /// Defines the BPU identifiers of the data processing logic layer of the account use case
    /// </summary>
    /// <remarks>Each DPL service points to its identifier through its static IBpuService.ServiceIdentifier property; the boot checks the identifier against the BpuaDomain, BpuaUseCase and BpuaApplicationLayer attributes of the service assembly. Identifiers the diagram does not define are added in a part of the class in the ManuallyAdded folder.</remarks>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets ChangingPassword BPU identifier
        /// </summary>
        public static IBpuIdentifier ChangingPassword
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DPL;
                bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.CHANGING_PASSWORD;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets InitializingUseCase BPU identifier
        /// </summary>
        public static IBpuIdentifier InitializingUseCase
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DPL;
                bpuIdentifier.TransitionName = BPUA.Framework.FA.Abstractions.TransitionsNames.INITIALIZING_USE_CASE;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets LoggingIn BPU identifier
        /// </summary>
        public static IBpuIdentifier LoggingIn
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DPL;
                bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.LOGGING_IN;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets Registering BPU identifier
        /// </summary>
        public static IBpuIdentifier Registering
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DPL;
                bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.REGISTERING;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets ResettingPassword BPU identifier
        /// </summary>
        public static IBpuIdentifier ResettingPassword
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DPL;
                bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.RESETTING_PASSWORD;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets SwitchingToAccountRegistration BPU identifier
        /// </summary>
        public static IBpuIdentifier SwitchingToAccountRegistration
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DPL;
                bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.SWITCHING_TO_ACCOUNT_REGISTRATION;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets SwitchingToPasswordChange BPU identifier
        /// </summary>
        public static IBpuIdentifier SwitchingToPasswordChange
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DPL;
                bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.SWITCHING_TO_PASSWORD_CHANGE;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets SwitchingToPasswordReset BPU identifier
        /// </summary>
        public static IBpuIdentifier SwitchingToPasswordReset
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.DPL;
                bpuIdentifier.TransitionName = BPUA.Account.Contracts.TransitionsNames.SWITCHING_TO_PASSWORD_RESET;

                return bpuIdentifier;
            }
        }
        #endregion
    }
}
