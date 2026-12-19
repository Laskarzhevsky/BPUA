using System;
using System.Collections.Generic;

namespace BPUA.CodeGeneration.Import
{
    /// <summary>
    /// Reports the problems found in a Visio drawing that keep it from being imported as a use case diagram
    /// </summary>
    public sealed class VisioDiagramImportException : Exception
    {
        #region Constructors
        /// <summary>
        /// Creates the exception from the problems found
        /// </summary>
        /// <param name="problems">One message per problem</param>
        public VisioDiagramImportException(List<string> problems) : base("The Visio drawing cannot be imported:" + Environment.NewLine + string.Join(Environment.NewLine, problems))
        {
            Problems = problems;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the problems found, one message per problem
        /// </summary>
        public List<string> Problems { get; }
        #endregion
    }
}
