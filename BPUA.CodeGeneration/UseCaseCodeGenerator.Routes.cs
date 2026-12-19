using BPUA.DiagramModel.Model;

using System.Collections.Generic;

namespace BPUA.CodeGeneration
{
    public sealed partial class UseCaseCodeGenerator
    {
        #region Request Routes
        /// <summary>
        /// Generates one request route per hop of every transition: the caller is the layer the request leaves, the target is the next
        /// layer of the transition's column. In SL the caller is the source state of the transition.
        /// </summary>
        void GenerateRequestRoutes()
        {
            string project = RootNamespace + ".RequestRouteHandlers";
            for (int i = 0; i < _diagram.Transitions.Count; i++)
            {
                BpuaDiagramTransition transition = _diagram.Transitions[i];
                if (!HasRequestRoutes(transition))
                {
                    continue;
                }

                List<string> column = transition.ApplicationLayerNames;
                string pascalName = NameConverter.ToPascalCase(transition.Name);

                for (int j = 0; j < column.Count - 1; j++)
                {
                    string callerLayerName = column[j];
                    string targetLayerName = column[j + 1];
                    string className = pascalName + "_" + callerLayerName;

                    string callerIdentifierName = pascalName;
                    if (callerLayerName == "SL")
                    {
                        callerIdentifierName = NameConverter.ToPascalCase(GetSourceState(transition).Name);
                    }

                    AddFile(project + "\\" + className + ".cs", $$"""
using BPUA.Framework.FA.Abstractions;
using BPUA.Framework.FA.ProcessComponents;
using BPUA.Framework.FA.Validation;
using {{ContractsNamespace}};

namespace {{project}}
{
    /// <summary>
    /// Provides {{className}} request routing functionality
    /// </summary>
    [RegisterAsRequestRoute]
    public class {{className}} : RequestRouteHandler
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
        /// Adds request data context validation rules
        /// </summary>
        protected override void AddRequestDataContextValidationRules()
        {
            RequestDataContextValidationRules.Add(new SkipDataSetValidation(typeof({{transition.DataContractName}}).Name, ComponentIdentifier));
        }

        /// <summary>
        /// Adds response data context validation rules
        /// </summary>
        protected override void AddResponseDataContextValidationRules()
        {
        }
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
