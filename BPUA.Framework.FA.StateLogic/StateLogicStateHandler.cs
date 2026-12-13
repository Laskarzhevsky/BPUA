using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.ProcessComponents;

using PocoDataSet.IData;

using System.Threading.Tasks;

namespace BPUA.Framework.FA.StateLogic
{
    /// <summary>
    /// Provides state handler functionality
    /// </summary>
    public abstract class StateLogicStateHandler : StateHandler, IStateHandler
    {
        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public StateLogicStateHandler() : base()
        {
        }

        /// <summary>
        /// Creates an instance, taking the state handler key as arguments
        /// </summary>
        /// <param name="stateHandlerKey">State handler key</param>
        public StateLogicStateHandler(string stateHandlerKey) : base(stateHandlerKey)
        {
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Handles request
        /// </summary>
        /// <param name="requestTransitionContext">Request transition context</param>
        /// <returns>Response transition context</returns>
        public override async Task<IDataSet?> HandleRequestAsync(IDataSet? requestTransitionContext)
        {
            RequestTransitionContext = requestTransitionContext;
            ResponseTransitionContext = requestTransitionContext;
            if (requestTransitionContext == null)
            {
                return ResponseTransitionContext;
            }

            ProcessRequest();
            await ProcessRequestAsync();
            FinalizeTransitionContextProcessing();
            return ResponseTransitionContext;
        }
        #endregion
    }
}
