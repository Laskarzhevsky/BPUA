using BPUA.Framework.FA.Abstractions;

namespace BPUA.Account.Contracts.SL
{
    /// <summary>
    /// Defines the BPU identifiers of the state logic layer of the account use case
    /// </summary>
    /// <remarks>Each SL service points to its identifier through its static IBpuService.ServiceIdentifier property; the boot checks the identifier against the BpuaDomain, BpuaUseCase and BpuaApplicationLayer attributes of the service assembly. Identifiers the diagram does not define are added in a part of the class in the ManuallyAdded folder.</remarks>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets Initial BPU identifier
        /// </summary>
        public static IBpuIdentifier Initial
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.SL;
                bpuIdentifier.StateName = BPUA.Framework.FA.Abstractions.StateNames.INITIAL;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets LoggedIn BPU identifier
        /// </summary>
        public static IBpuIdentifier LoggedIn
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.SL;
                bpuIdentifier.StateName = BPUA.Account.Contracts.StateNames.LOGGED_IN;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets Registered BPU identifier
        /// </summary>
        public static IBpuIdentifier Registered
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.SL;
                bpuIdentifier.StateName = BPUA.Account.Contracts.StateNames.REGISTERED;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets WaitingForAccountRegistration BPU identifier
        /// </summary>
        public static IBpuIdentifier WaitingForAccountRegistration
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.SL;
                bpuIdentifier.StateName = BPUA.Account.Contracts.StateNames.WAITING_FOR_ACCOUNT_REGISTRATION;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets WaitingForPasswordChange BPU identifier
        /// </summary>
        public static IBpuIdentifier WaitingForPasswordChange
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.SL;
                bpuIdentifier.StateName = BPUA.Account.Contracts.StateNames.WAITING_FOR_PASSWORD_CHANGE;

                return bpuIdentifier;
            }
        }

        /// <summary>
        /// Gets WaitingForPasswordReset BPU identifier
        /// </summary>
        public static IBpuIdentifier WaitingForPasswordReset
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
                bpuIdentifier.UseCaseName = BPUA.Account.Contracts.UseCaseName.ACCOUNT;
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.SL;
                bpuIdentifier.StateName = BPUA.Account.Contracts.StateNames.WAITING_FOR_PASSWORD_RESET;

                return bpuIdentifier;
            }
        }
        #endregion
    }
}
