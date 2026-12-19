namespace BPUA.CodeGeneration.Model
{
    /// <summary>
    /// Names the use case a diagram describes. The generated namespaces and project names are the domain name and the use case name
    /// joined by a dot, for example BPUA.Account.
    /// </summary>
    public sealed class BpuaDiagramMetadata
    {
        #region Constructors

        public BpuaDiagramMetadata()
        {
            DomainName = string.Empty;
            UseCaseName = string.Empty;
            Description = string.Empty;
        }

        #endregion

        #region Properties

        public string DomainName { get; set; }

        public string UseCaseName { get; set; }

        /// <summary>
        /// Gets or sets a note for the reader of the diagram file, for example where it was imported from
        /// </summary>
        public string Description { get; set; }

        #endregion
    }
}
