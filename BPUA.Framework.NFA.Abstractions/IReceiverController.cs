using System;

namespace BPUA.Framework.NFA.Abstractions
{
    /// <summary>
    /// Defines receiver controller functionality
    /// </summary>
    public interface IReceiverController : IDisposable
    {
        #region Properties
        /// <summary>
        /// Gets flag indicating whether application initialized
        /// </summary>
        bool ApplicationInitialized
        {
            get;
        }

        /// <summary>
        /// Gets host URL
        /// </summary>
        string? HostUrl
        {
            get;
        }
        #endregion
    }
}
