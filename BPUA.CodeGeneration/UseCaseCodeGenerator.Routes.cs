using System.Collections.Generic;

namespace BPUA.CodeGeneration
{
    public sealed partial class UseCaseCodeGenerator
    {
        #region Request Routes
        /// <summary>
        /// Generates one request route per hop of every routed transition: the caller is the layer the request leaves, the target is the
        /// next layer of the pipeline. In SL the caller is the source state of the transition.
        /// </summary>
        void GenerateRequestRoutes()
        {
            string project = RootNamespace + ".RequestRouteHandlers";
            for (int i = 0; i < _transitions.Count; i++)
            {
                PipelineTransition transition = _transitions[i];
                if (!transition.IsRouted)
                {
                    continue;
                }

                List<string> column = transition.LayerNames;
                string pascalName = NameConverter.ToPascalCase(transition.Name);

                for (int j = 0; j < column.Count - 1; j++)
                {
                    string callerLayerName = column[j];
                    string targetLayerName = column[j + 1];
                    string className = pascalName + "_" + callerLayerName;

                    string callerIdentifierName = pascalName;
                    if (callerLayerName == "SL")
                    {
                        callerIdentifierName = NameConverter.ToPascalCase(transition.SourceStateName);
                    }

                    AddFile(project + "\\" + GeneratedFolderName + "\\" + className + ".cs", $$"""
using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.ProcessComponents;
using BPUA.Framework.FA.Validation;

namespace {{project}}
{
    /// <summary>
    /// Provides {{className}} request routing functionality
    /// </summary>
    [RegisterAsRequestRoute]
    public partial class {{className}} : RequestRouteHandler
    {
        #region Identification
        /// <summary>
        /// Gets request route key
        /// </summary>
        public static string RequestRouteKey
        {
            get
            {
                return KeyCompiler.CompileRequestRouteKey({{ContractsNamespace}}.{{callerLayerName}}.RequestNames.{{transition.Name}}, {{ContractsNamespace}}.{{callerLayerName}}.BpuIdentifiers.{{callerIdentifierName}});
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public {{className}}() : base(RequestRouteKey)
        {
            TargetRequestHandlerBpuIdentifier = {{ContractsNamespace}}.{{targetLayerName}}.BpuIdentifiers.{{pascalName}};
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Adds request data context validation rules: the manually added ones, otherwise no validation
        /// </summary>
        protected override void AddRequestDataContextValidationRules()
        {
            AddManuallyAddedRequestDataContextValidationRules();
            if (RequestDataContextValidationRules.Count == 0)
            {
                RequestDataContextValidationRules.Add(new SkipDataSetValidation());
            }
        }

        /// <summary>
        /// Adds response data context validation rules: the manually added ones, otherwise no validation
        /// </summary>
        protected override void AddResponseDataContextValidationRules()
        {
            AddManuallyAddedResponseDataContextValidationRules();
            if (ResponseDataContextValidationRules.Count == 0)
            {
                ResponseDataContextValidationRules.Add(new SkipDataSetValidation());
            }
        }
        #endregion

        #region Partial Methods
        /// <summary>
        /// Adds the request data context validation rules of the route; implemented, when needed, in a part of the class in the ManuallyAdded folder
        /// </summary>
        partial void AddManuallyAddedRequestDataContextValidationRules();

        /// <summary>
        /// Adds the response data context validation rules of the route; implemented, when needed, in a part of the class in the ManuallyAdded folder
        /// </summary>
        partial void AddManuallyAddedResponseDataContextValidationRules();
        #endregion
    }
}
""", GeneratedFileOwnership.Owned, false);
                }
            }
        }
        #endregion
    }
}
