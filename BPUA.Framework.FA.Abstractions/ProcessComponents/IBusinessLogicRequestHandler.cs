using System.Collections.Generic;

namespace BPUA.Framework.FA.Abstractions
{
    /// <summary>
    /// Defines business logic request handler functionality
    /// </summary>
    public interface IBusinessLogicRequestHandler : IRequestHandler
    {
        #region Properties
        /// <summary>
        /// Gets the names of the states the transition may end in. Business logic is the only layer that decides the target state,
        /// and it chooses one of these; a transition with several target states is a fork.
        /// </summary>
        IReadOnlyList<string> TargetStateNames
        {
            get;
        }
        #endregion
    }
}
