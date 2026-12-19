using BPUA.DiagramModel.Enums;
using System.Collections.Generic;

namespace BPUA.DiagramModel.Model
{
    /// <summary>
    /// Represents a directed transition between two diagram nodes.
    /// </summary>
    public sealed class BpuaDiagramTransition
    {
        #region Constructors

        public BpuaDiagramTransition()
        {
            Id = string.Empty;
            Name = string.Empty;
            DisplayText = string.Empty;
            FromNodeId = string.Empty;
            ToNodeId = string.Empty;
            ApplicationLayerName = string.Empty;
            ApplicationLayerNames = new List<string>();
            DataContractName = string.Empty;
            TransitionClassName = string.Empty;
            HandlerClassName = string.Empty;
            GuardName = string.Empty;
            Description = string.Empty;
            TransitionType = BpuaTransitionType.Unknown;
            Properties = new Dictionary<string, string>();
        }

        #endregion

        #region Identity

        public string Id { get; set; }

        public string Name { get; set; }

        public string DisplayText { get; set; }

        #endregion

        #region Endpoints

        public string FromNodeId { get; set; }

        public string ToNodeId { get; set; }

        #endregion

        #region BPUA Semantics

        public BpuaTransitionType TransitionType { get; set; }

        public string ApplicationLayerName { get; set; }

        /// <summary>
        /// Gets or sets the column of application layers the transition passes through, in order, for example SL, BL, DPL, DAL.
        /// Each layer gets a transition handler; each pair of neighbouring layers gets a request route.
        /// When the column starts with SL, the source state of the transition requests it.
        /// </summary>
        public List<string> ApplicationLayerNames { get; set; }

        /// <summary>
        /// Gets or sets the name of the data contract the transition carries, for example IAccount
        /// </summary>
        public string DataContractName { get; set; }

        public string TransitionClassName { get; set; }

        public string HandlerClassName { get; set; }

        public string GuardName { get; set; }

        public string Description { get; set; }

        #endregion

        #region Extensibility

        public Dictionary<string, string> Properties { get; set; }

        #endregion
    }
}
