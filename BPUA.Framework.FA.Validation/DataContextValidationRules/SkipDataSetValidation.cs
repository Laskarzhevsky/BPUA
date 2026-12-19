using BPUA.Framework.FA.Abstractions;

using PocoDataSet.IData;

namespace BPUA.Framework.FA.Validation
{
    /// <summary>
    /// Skips validation of the entire data set
    /// </summary>
    /// <remarks>The rule does not look at any data table, so unlike the other rules it needs neither a data table name nor a request handler name.</remarks>
    public class SkipDataSetValidation : IValidationRule
    {
        #region Public Methods
        /// <summary>
        /// Validates data context against the rule.
        /// IValidationRule interface implementation
        /// </summary>
        /// <param name="dataContext">The data context to validate.</param>
        /// <returns>Always true, because the data set validation is skipped</returns>
        public bool Validate(IDataSet? dataContext)
        {
            return true;
        }
        #endregion
    }
}
