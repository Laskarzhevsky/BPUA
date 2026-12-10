using PocoDataSet.IData;

using System.Threading.Tasks;

namespace BPUA.Framework.FA.Abstractions
{
    /// <summary>
    /// Defines state handler functionality
    /// </summary>
    public interface IStateHandler : IRequestHandler
    {
        /// <summary>
        /// Initializes the state handler
        /// </summary>
        /// <returns>Response transition context</returns>
        Task<IDataSet?> Initialize();
    }
}
