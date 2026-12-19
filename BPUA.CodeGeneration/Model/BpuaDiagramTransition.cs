using System.Collections.Generic;

namespace BPUA.CodeGeneration.Model
{
    /// <summary>
    /// Represents a transition from a state to one or more states
    /// </summary>
    public sealed class BpuaDiagramTransition
    {
        #region Constructors

        public BpuaDiagramTransition()
        {
            Name = string.Empty;
            FromStateName = string.Empty;
            ToStateNames = new List<string>();
        }

        #endregion

        #region Properties

        public string Name { get; set; }

        public string FromStateName { get; set; }

        /// <summary>
        /// Gets or sets the names of the states the transition may end in. A transition with one destination always ends there.
        /// A transition with several destinations is a fork: business logic chooses the destination, and until business logic
        /// decides otherwise the process stays in the source state.
        /// </summary>
        public List<string> ToStateNames { get; set; }

        #endregion
    }
}
