using BPUA.Framework.FA.Abstractions;
using BPUA.Application.NonFunctionalContracts;
using BPUA.Framework.FA.Abstractions;

using PocoDataSet.IData;
using PocoDataSet.SqlServerDataAdapter;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BPUA.InfrastructureServer.DAL
{
    /// <summary>
    /// RegisteringHost service handler
    /// </summary>
    [RegisterAsBpuaService]
    public partial class RegisteringHostRequestHandler : BPUA.Framework.FA.DataAccessLogic.DataAccessLogicRequestHandler
    {
        #region Identification
        /// <summary>
        /// Gets service keys
        /// </summary>
        public static string ServiceKey
        {
            get
            {
                return KeyCompiler.CompileRequestHandlerKey(BPUA.InfrastructureServer.Contracts.DAL.RequestHandlers.BpuIdentifiers.RegisteringHost);
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public RegisteringHostRequestHandler() : base(ServiceKey)
        {
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Processes request asynchronously
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            if (RequestTransitionContext == null)
            {
                return;
            }

            GetConnectionString();
            SqlDataAdapter adapter = new SqlDataAdapter(ConnectionString);

            IDataTable hostedApplicationLayerTable = RequestTransitionContext.Tables[typeof(IHostedApplicationLayer).Name];
            SqlTableValuedParameterInfo sqlTableValuedParameterInfo = new SqlTableValuedParameterInfo("@HostedApplicationLayer", "dbo.HostedApplicationLayer", hostedApplicationLayerTable);
            SqlTableValuedParameterInfo[] sqlTableValuedParameterInfos = new SqlTableValuedParameterInfo[1];
            sqlTableValuedParameterInfos[0] = sqlTableValuedParameterInfo;

            await adapter.ExecuteNonQueryAsync(
                "[HostedApplicationLayer].[SynchronizeHostedApplicationLayers]",
                true,
                sqlTableValuedParameterInfos,
                null);
        }
        #endregion
    }
}
