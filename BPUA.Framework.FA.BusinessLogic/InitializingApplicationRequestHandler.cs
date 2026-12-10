/*
using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.Abstractions;

using BPUA.Framework.FA.PocoDataSetExtensions;
using PocoDataSet.IData;

using System.Threading.Tasks;

namespace BPUA.Framework.FA.BusinessLogic
{
    [RegisterAsBpuaService]
    public class InitializingApplicationRequestHandler : BusinessLogicRequestHandler, IBusinessLogicRequestHandler
    {
        #region Identification
        public static string DomainName = BPUA.Framework.FA.Abstractions.DomainNames.BPUA;
        public static string UseCaseName = BPUA.Framework.FA.Abstractions.UseCaseNames.APPLICATION;
        public static string ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.BL;
        public static string StateName = default!;
        public static string TransitionName = BPUA.Framework.FA.Abstractions.TransitionsNames.INITIALIZING_APPLICATION;

        /// <summary>
        /// Gets service key
        /// </summary>
        public static string ServiceKey
        {
            get
            {
                return KeyCompiler.CompileRequestHandlerKey(DomainName, UseCaseName, ApplicationLayerName, StateName, TransitionName);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public InitializingApplicationRequestHandler() : base(DomainName, UseCaseName, ApplicationLayerName, StateName, TransitionName)
        {
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Handles request
        /// </summary>
        /// <param name="requestTransitionContext">Request transition context</param>
        /// <returns>Response transition context</returns>
        public override async Task<IDataSet?> HandleRequestAsync(IDataSet? requestTransitionContext)
        {
            if (requestTransitionContext == null)
            {
                return requestTransitionContext;
            }

            RouteTransitionContextEventArgs routeTransitionContextEventArgs = new RouteTransitionContextEventArgs(requestTransitionContext);
            await RaiseServiceRequestEventAsync(routeTransitionContextEventArgs, BPUA.Framework.FA.Abstractions.RequestNames.INITIALIZING_APPLICATION);

            IDataSet? responseTransitionContext = routeTransitionContextEventArgs.TransitionContext;
            if (responseTransitionContext == null)
            {
                return responseTransitionContext;
            }

            responseTransitionContext.InitializeTransitions();
            return responseTransitionContext;
        }
        #endregion
    }
}
*/