using BPUA.Framework.FA.Abstractions;

using PocoDataSet.Extensions;
using PocoDataSet.IData;

namespace BPUA.Framework.FA.PocoDataSetExtensions
{
    /// <summary>
    /// Contains data set extension methods
    /// </summary>
    public static partial class DataSetExtensions
    {
        #region Public Methods
        /// <summary>
        /// Gets message data table
        /// </summary>
        /// <param name="dataSet">Data set</param>
        /// <returns>Message data table</returns>
        internal static IDataTable GetMessageDataTable (this IDataSet? dataSet)
        {
            if (dataSet == null)
            {
                return default!;
            }

            IDataTable? messageDataTable = null;
            dataSet.TryGetTable(BPUA.Framework.FA.Abstractions.TableNames.MESSAGE, out messageDataTable);
            if (messageDataTable == null)
            {
                messageDataTable = dataSet.AddNewTableFromPocoInterface(BPUA.Framework.FA.Abstractions.TableNames.MESSAGE, typeof(IMessage));
            }

            return messageDataTable;
        }
        #endregion
    }
}
