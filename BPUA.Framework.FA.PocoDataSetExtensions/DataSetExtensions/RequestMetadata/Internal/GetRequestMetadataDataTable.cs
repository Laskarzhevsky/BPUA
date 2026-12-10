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
        /// Gets request metadata data table
        /// </summary>
        /// <param name="dataSet">Data set</param>
        /// <returns>Request metadata dta table</returns>
        internal static IDataTable GetRequestMetadataDataTable(this IDataSet? dataSet)
        {
if (dataSet == null)
{
    return default!;
}

IDataTable? requestMetadataDataTable = null;
dataSet.TryGetTable(BPUA.Framework.FA.Abstractions.TableNames.REQUEST_METADATA, out requestMetadataDataTable);
if (requestMetadataDataTable == null)
{
    requestMetadataDataTable = dataSet.AddNewTableFromPocoInterface(BPUA.Framework.FA.Abstractions.TableNames.REQUEST_METADATA, typeof(IRequestMetadata));
}

return requestMetadataDataTable;
        }
        #endregion
    }
}
