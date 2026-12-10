using BPUA.Framework.FA.Abstractions;

using BPUA.Framework.FA.PocoDataSetExtensions;
using PocoDataSet.IData;

namespace BPUA.Framework.FA.Validation
{
    /// <summary>
    /// Verifies that data set is empty.
    /// </summary>
    public class DataSetMustBeEmpty : ValidationRule
    {
        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        /// <param name="dataTableName">Data table name</param>
        /// <param name="requestHandlerTypeFullName">Request handler type full name</param>
        public DataSetMustBeEmpty(string dataTableName, string requestHandlerTypeFullName) : base(dataTableName, requestHandlerTypeFullName)
        {
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Validates data context against the rule.
        /// IValidationRule interface implementation
        /// </summary>
        /// <param name="dataContext">The data context to validate.</param>
        /// <returns>True if the data context is valid; otherwise, false.</returns>
        public override bool Validate(IDataSet? dataContext)
        {
            if (dataContext == null)
            {
                return false;
            }

            if (dataContext.Tables.Count > 0)
            {
                dataContext.AddMessage(MessageType.Error, $"{this.GetType().Name}", $"Data set must be empty at transition handler {RequestHandlerTypeFullName}");
                return false;
            }

            return true;
        }
        #endregion
    }
}
