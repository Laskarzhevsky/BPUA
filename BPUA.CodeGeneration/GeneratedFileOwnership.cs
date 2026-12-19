namespace BPUA.CodeGeneration
{
    /// <summary>
    /// Defines who owns a generated file
    /// </summary>
    public enum GeneratedFileOwnership
    {
        /// <summary>
        /// The generator owns the file: it is rewritten on every run and must never be edited by hand
        /// </summary>
        Owned = 0,

        /// <summary>
        /// The generator writes a starting version only when the file does not exist yet; after that it belongs to the developer, who writes the behaviour in it
        /// </summary>
        CreatedOnce = 1
    }
}
