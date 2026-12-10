using BPUA.Framework.FA.Abstractions;

using PocoDataSet.IData;

using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace BPUA.Framework.FA.Abstractions
{
    /// <summary>
    /// Defines request handler functionality
    /// </summary>
    public interface IRequestHandler : IDisposable, IBpuaService
    {
        #region Events
        /// <summary>
        /// Request service
        /// </summary>
        public event Func<object?, ServiceRequestEventArgs, Task>? ServiceRequestEvent;
        #endregion

        #region Methods
        /// <summary>
        /// Handles request
        /// </summary>
        /// <param name="transitionContext">Request transition context</param>
        /// <returns>Response transition context</returns>
        Task<IDataSet?> HandleRequestAsync(IDataSet? transitionContext);

        /// <summary>
        /// Raises service request event
        /// </summary>
        /// <param name="args">Event arguments</param>
        /// <param name="eventName">Event name</param>
//        Task RaiseServiceRequestEventAsync(EventArgs args, string eventName);
        #endregion

        #region Properties
        /// <summary>
        /// Gets or sets BPUA application
        /// </summary>
        IBpuaApplication BpuaApplication
        {
            get; set;
        }

        /// <summary>
        /// Gets BPU identifier
        /// </summary>
        IBpuIdentifier BpuIdentifier
        {
            get;
        }

        /// <summary>
        /// Gets component identifier
        /// </summary>
        string ComponentIdentifier
        {
            get;
        }

        /// <summary>
        /// Gets or sets transition context
        /// </summary>
        IDataSet? TransitionContext
        {
            get; set;
        }
        #endregion
    }
}
