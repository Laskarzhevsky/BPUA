namespace BPUA.CodeGeneration.Enums
{
    /// <summary>
    /// Defines the role of a state in a BPUA use case diagram.
    /// </summary>
    public enum BpuaStateRole
    {
        Regular = 0,

        /// <summary>
        /// A state with no outgoing transition; the use case ends there
        /// </summary>
        Exit = 2,

        /// <summary>
        /// The initial pseudo state of the use case, drawn as a filled circle; its name is the framework state name INITIAL
        /// </summary>
        Initial = 3
    }
}
