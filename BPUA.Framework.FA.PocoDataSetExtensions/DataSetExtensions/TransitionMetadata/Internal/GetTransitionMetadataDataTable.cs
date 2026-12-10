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
        /// Gets transition metadata data table
        /// </summary>
        /// <param name="dataSet">Data set</param>
        /// <returns>Transition metadata data table</returns>
        internal static IDataTable GetTransitionMetadataDataTable(this IDataSet? dataSet)
        {
if (dataSet == null)
{
    return default!;
}

IDataTable? transitionMetadataDataTable = null;
dataSet.TryGetTable(BPUA.Framework.FA.Abstractions.TableNames.TRANSITION_METADATA, out transitionMetadataDataTable);
if (transitionMetadataDataTable == null)
{
    transitionMetadataDataTable = dataSet.AddNewTableFromPocoInterface(BPUA.Framework.FA.Abstractions.TableNames.TRANSITION_METADATA, typeof(ITransitionMetadata));
}

return transitionMetadataDataTable;
        }
        #endregion
    }
}
