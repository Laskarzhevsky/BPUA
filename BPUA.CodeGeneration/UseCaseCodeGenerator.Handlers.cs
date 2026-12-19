using BPUA.CodeGeneration.Model;

using System.Collections.Generic;
using System.Text;

namespace BPUA.CodeGeneration
{
    public sealed partial class UseCaseCodeGenerator
    {
        #region Transition Handlers
        /// <summary>
        /// Generates the transition handlers of the BL, DPL and DAL layers. The handler file, which holds the identification and calls
        /// the activity, is owned by the generator. The activity file holds the behaviour and is written only once: a layer followed by
        /// another layer passes the request on, the last layer of the pipeline does nothing yet. Until business logic decides, a fork
        /// stays in its source state.
        /// </summary>
        void GenerateTransitionHandlers()
        {
            for (int i = 0; i < _transitions.Count; i++)
            {
                PipelineTransition transition = _transitions[i];
                List<string> column = transition.LayerNames;
                string pascalName = NameConverter.ToPascalCase(transition.Name);
                string handlerClassName = GetTransitionHandlerClassName(transition);

                for (int j = 0; j < column.Count; j++)
                {
                    string layerName = column[j];
                    if (layerName == "SL")
                    {
                        // In SL the source state handler requests the transition
                        continue;
                    }

                    string project = RootNamespace + "." + layerName;
                    string layerNamespace = RootNamespace + "." + layerName;
                    string summary = $"Provides functionality of the transition handler for the \"{pascalName}\" transition of the {UseCaseText} use case in the {GetLayerText(layerName)} application layer";

                    // Business logic is the only layer that decides the target state, so only its handler names the states it may choose
                    StringBuilder targetStateNames = new StringBuilder();
                    if (layerName == "BL")
                    {
                        for (int k = 0; k < transition.DestinationStateNames.Count; k++)
                        {
                            targetStateNames.Append("\n            AddTargetStateName(" + GetStateNameReference(transition.DestinationStateNames[k]) + ");");
                        }
                    }

                    AddFile(project + "\\" + GeneratedFolderName + "\\" + pascalName + "\\" + handlerClassName + ".cs", $$"""
using BPUA.Framework.FA.Abstractions;

using System.Threading.Tasks;

namespace {{layerNamespace}}
{
    /// <summary>
    /// {{summary}}
    /// </summary>
    [RegisterAsBpuaService]
    public partial class {{handlerClassName}} : {{GetRequestHandlerBaseClassName(layerName)}}, IBpuService
    {
        #region Identification
        /// <summary>
        /// Gets the contract BPU identifier the handler implements
        /// </summary>
        public static IBpuIdentifier ServiceIdentifier
        {
            get
            {
                return {{ContractsNamespace}}.{{layerName}}.BpuIdentifiers.{{pascalName}};
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public {{handlerClassName}}() : base(KeyCompiler.CompileServiceKey(ServiceIdentifier))
        {{{targetStateNames}}
        }
        #endregion

        #region Overridden Methods
        /// <summary>
        /// Processes request asynchronously
        /// </summary>
        protected override async Task ProcessRequestAsync()
        {
            await {{pascalName}}();
        }
        #endregion
    }
}
""", GeneratedFileOwnership.Owned, true);

                    string activityStatement = "await RaiseServiceRequestEventAsync(RequestNames." + transition.Name + ");";
                    if (j == column.Count - 1)
                    {
                        activityStatement = "await Task.CompletedTask;";
                    }

                    AddFile(project + "\\" + ManuallyAddedFolderName + "\\" + pascalName + "\\" + pascalName + ".cs", $$"""
using {{ContractsNamespace}}.{{layerName}};

using System.Threading.Tasks;

namespace {{layerNamespace}}
{
    /// <summary>
    /// {{summary}}
    /// </summary>
    public partial class {{handlerClassName}}
    {
        #region Private Methods
        /// <summary>
        /// {{NameConverter.ToSentence(transition.Name)}} request
        /// </summary>
        async Task {{pascalName}}()
        {
            {{activityStatement}}
        }
        #endregion
    }
}
""", GeneratedFileOwnership.CreatedOnce, true);
                }
            }
        }

        /// <summary>
        /// Gets the framework base class of the request handlers of an application layer
        /// </summary>
        /// <param name="layerName">Application layer name</param>
        /// <returns>Full base class name</returns>
        static string GetRequestHandlerBaseClassName(string layerName)
        {
            if (layerName == "BL")
            {
                return "BPUA.Framework.FA.BusinessLogic.BusinessLogicRequestHandler";
            }
            else if (layerName == "DPL")
            {
                return "BPUA.Framework.FA.DataProcessingLogic.DataProcessingLogicRequestHandler";
            }
            else
            {
                return "BPUA.Framework.FA.DataAccessLogic.DataAccessLogicRequestHandler";
            }
        }
        #endregion

        #region State Handlers
        /// <summary>
        /// Generates the identification part of the state handler of every state, one per state of the diagram. Which transition a state
        /// handler requests is behaviour, written by the developer in a part of the class in the ManuallyAdded folder when the state has any.
        /// </summary>
        void GenerateStateHandlers()
        {
            List<BpuaDiagramState> states = GetStates();
            for (int i = 0; i < states.Count; i++)
            {
                BpuaDiagramState state = states[i];
                string pascalName = NameConverter.ToPascalCase(state.Name);
                string handlerClassName = GetStateHandlerClassName(state);
                string project = RootNamespace + ".SL";

                AddFile(project + "\\" + GeneratedFolderName + "\\" + handlerClassName + ".cs", $$"""
using BPUA.Framework.FA.Abstractions;

namespace {{RootNamespace}}.SL
{
    /// <summary>
    /// Provides functionality of the state handler for "{{pascalName}}" state of the {{UseCaseText}} use case in the state logic application layer
    /// </summary>
    [RegisterAsBpuaService]
    public partial class {{handlerClassName}} : BPUA.Framework.FA.StateLogic.StateLogicStateHandler, IBpuService
    {
        #region Identification
        /// <summary>
        /// Gets the contract BPU identifier the handler implements
        /// </summary>
        public static IBpuIdentifier ServiceIdentifier
        {
            get
            {
                return {{ContractsNamespace}}.SL.BpuIdentifiers.{{pascalName}};
            }
        }
        #endregion

        #region Constructors
        /// <summary>
        /// Default constructor
        /// </summary>
        public {{handlerClassName}}() : base(KeyCompiler.CompileServiceKey(ServiceIdentifier))
        {
        }
        #endregion
    }
}
""", GeneratedFileOwnership.Owned, true);
            }
        }
        #endregion

        #region Assembly Attributes
        /// <summary>
        /// Generates the assembly attributes of every layer project and of the request route project
        /// </summary>
        void GenerateAssemblyAttributes()
        {
            List<string> layers = GetLayers();
            for (int i = 0; i < layers.Count; i++)
            {
                string layerName = layers[i];
                AddFile(RootNamespace + "." + layerName + "\\" + GeneratedFolderName + "\\RegisterAsBPUAServiceAssembly.cs", $$"""
using BPUA.Framework.FA.Abstractions;

[assembly: LoadBPUAAssembly]
[assembly: RegisterAsBpuaServiceAssembly]
[assembly: BpuaDomain(DomainNames.{{_diagram.Metadata.DomainName}})]
[assembly: BpuaUseCase({{ContractsNamespace}}.UseCaseName.{{UseCaseConstantName}})]
[assembly: BpuaApplicationLayer(ApplicationLayersNames.{{layerName}})]
""", GeneratedFileOwnership.Owned, true);
            }

            AddFile(RootNamespace + ".RequestRouteHandlers\\" + GeneratedFolderName + "\\RegisterAsBPUARouteHandlerAssembly.cs", """
using BPUA.Framework.FA.Abstractions;

[assembly: LoadBPUAAssembly]
[assembly: RegisterAsBPUARouteHandlerAssemblyAttribute]
""", GeneratedFileOwnership.Owned, true);
        }
        #endregion
    }
}
