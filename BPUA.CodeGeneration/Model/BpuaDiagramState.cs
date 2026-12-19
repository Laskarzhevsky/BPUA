using BPUA.CodeGeneration.Enums;

namespace BPUA.CodeGeneration.Model
{
    /// <summary>
    /// Represents a state of the use case state machine
    /// </summary>
    public sealed class BpuaDiagramState
    {
        #region Constructors

        public BpuaDiagramState()
        {
            Name = string.Empty;
            StateRole = BpuaStateRole.Regular;
        }

        #endregion

        #region Properties

        public string Name { get; set; }

        public BpuaStateRole StateRole { get; set; }

        #endregion
    }
}
