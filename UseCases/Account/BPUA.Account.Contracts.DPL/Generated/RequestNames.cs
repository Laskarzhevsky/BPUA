namespace BPUA.Account.Contracts.DPL
{
    /// <summary>
    /// Defines the names of the requests the data processing logic layer of the account use case makes
    /// </summary>
    /// <remarks>A request is named after the transition that serves it; the class derives from TransitionsNames only so that the names are not declared twice.</remarks>
    public class RequestNames : TransitionsNames
    {
        #region Constructors
        /// <summary>
        /// The class only holds names
        /// </summary>
        protected RequestNames()
        {
        }
        #endregion
    }
}
