namespace BPUA.Framework.NFA.Boot
{
    /// <summary>
    /// Provides BPUA platform bootstrapper functionality
    /// </summary>
    public partial class BpuaPlatformBootstrapper
    {
        #region Methods
        /// <summary>
        /// Loads static assemblies
        /// </summary>
        void LoadStaticAssemblies()
        {
            ListOfLoadedAssemblies.Add(typeof(BPUA.Framework.FA.BusinessLogic.AssemblyReference).Assembly);
            ListOfLoadedAssemblies.Add(typeof(BPUA.Framework.FA.DataAccessLogic.AssemblyReference).Assembly);
            ListOfLoadedAssemblies.Add(typeof(BPUA.Framework.FA.DataProcessingLogic.AssemblyReference).Assembly);
            ListOfLoadedAssemblies.Add(typeof(BPUA.Framework.Bridge.Orchestration.AssemblyReference).Assembly);
            //            ListOfLoadedAssemblies.Add(typeof(BPUA.SqlServer.EventHandlers.AssemblyReference).Assembly);
        }
        #endregion
    }
}
