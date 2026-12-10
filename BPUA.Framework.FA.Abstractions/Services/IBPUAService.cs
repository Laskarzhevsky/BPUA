using System;
using System.Threading.Tasks;

namespace BPUA.Framework.FA.Abstractions
{
    /// <summary>
    /// Defines BPUA application service functionality
    /// </summary>
    public interface IBpuaService
    {
        #region Methods
        /// <summary>
        /// Initializes component
        /// </summary>
        /// <param name="bppApplication">BPUA application</param>
        Task InitializeComponent(IBpuaApplication bppApplication);
        #endregion

        #region Event Handlers
        /// <summary>
        /// Handles event asynchronously
        /// </summary>
        /// <param name="sender">Event source</param>
        /// <param name="args">Event arguments</param>
        Task HandleAsync(object? sender, EventArgs args);
        #endregion
    }
}
