using System.Collections.Generic;

namespace BPUA.CodeGeneration
{
    /// <summary>
    /// A transition of the use case as BPUA executes it: a pipeline of one handler per application layer
    /// </summary>
    /// <remarks>The diagram only defines the state machine. The pipeline is the fixed BPUA rule: a transition of the diagram passes
    /// SL, BL, DPL and DAL, where SL is the state handler of the source state; the framework transition that initializes the use case
    /// passes BL, DPL and DAL and is called directly, without routes.</remarks>
    public sealed class PipelineTransition
    {
        #region Constructors
        /// <summary>
        /// Creates a pipeline transition
        /// </summary>
        /// <param name="name">Transition constant name, for example LOGGING_IN</param>
        /// <param name="layerNames">Application layers the transition passes, in order</param>
        /// <param name="sourceStateName">Constant name of the source state, empty for the initialization transition</param>
        /// <param name="destinationStateNames">Constant names of the states the transition may end in</param>
        /// <param name="isRouted">Whether each hop between two layers gets a request route</param>
        public PipelineTransition(string name, List<string> layerNames, string sourceStateName, List<string> destinationStateNames, bool isRouted)
        {
            Name = name;
            LayerNames = layerNames;
            SourceStateName = sourceStateName;
            DestinationStateNames = destinationStateNames;
            IsRouted = isRouted;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the constant names of the states the transition may end in; more than one makes the transition a fork
        /// </summary>
        public List<string> DestinationStateNames
        {
            get;
        }

        /// <summary>
        /// Gets whether each hop between two layers gets a request route
        /// </summary>
        public bool IsRouted
        {
            get;
        }

        /// <summary>
        /// Gets the application layers the transition passes, in order
        /// </summary>
        public List<string> LayerNames
        {
            get;
        }

        /// <summary>
        /// Gets the transition constant name, for example LOGGING_IN
        /// </summary>
        public string Name
        {
            get;
        }

        /// <summary>
        /// Gets the constant name of the source state, empty for the initialization transition
        /// </summary>
        public string SourceStateName
        {
            get;
        }
        #endregion
    }
}
