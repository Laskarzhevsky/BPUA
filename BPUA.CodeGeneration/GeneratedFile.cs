namespace BPUA.CodeGeneration
{
    /// <summary>
    /// Describes one file the generator produces
    /// </summary>
    public sealed class GeneratedFile
    {
        #region Constructors
        /// <summary>
        /// Creates a generated file
        /// </summary>
        /// <param name="relativePath">Path relative to the use case folder, with backslashes</param>
        /// <param name="content">File content with CRLF line endings</param>
        /// <param name="ownership">Whether the generator owns the file or only creates it once</param>
        /// <param name="withByteOrderMark">Whether the file starts with a UTF-8 byte order mark</param>
        public GeneratedFile(string relativePath, string content, GeneratedFileOwnership ownership, bool withByteOrderMark)
        {
            RelativePath = relativePath;
            Content = content;
            Ownership = ownership;
            WithByteOrderMark = withByteOrderMark;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the file content with CRLF line endings
        /// </summary>
        public string Content
        {
            get;
        }

        /// <summary>
        /// Gets whether the generator owns the file or only creates it once
        /// </summary>
        public GeneratedFileOwnership Ownership
        {
            get;
        }

        /// <summary>
        /// Gets the path relative to the solution folder, with backslashes
        /// </summary>
        public string RelativePath
        {
            get;
        }

        /// <summary>
        /// Gets whether the file starts with a UTF-8 byte order mark
        /// </summary>
        public bool WithByteOrderMark
        {
            get;
        }
        #endregion
    }
}
