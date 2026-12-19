using System.Collections.Generic;

namespace BPUA.CodeGeneration.Model
{
    /// <summary>
    /// Root model for one BPUA use case state diagram.
    /// It is imported from the Visio drawing of the use case and holds only the contract: states and transitions.
    /// </summary>
    public sealed class BpuaDiagram
    {
        #region Constructors

        public BpuaDiagram()
        {
            Metadata = new BpuaDiagramMetadata();
            States = new List<BpuaDiagramState>();
            Transitions = new List<BpuaDiagramTransition>();
        }

        #endregion

        #region Properties

        public BpuaDiagramMetadata Metadata { get; set; }

        public List<BpuaDiagramState> States { get; set; }

        public List<BpuaDiagramTransition> Transitions { get; set; }

        #endregion
    }
}
