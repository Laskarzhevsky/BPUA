using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.ProcessComponents;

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
    }
}
