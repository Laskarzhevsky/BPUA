using BPUA.CodeGeneration.Enums;
using BPUA.CodeGeneration.Model;

using System;
using System.Collections.Generic;
using System.Reflection;

namespace BPUA.CodeGeneration
{
    /// <summary>
    /// Generates the structural code of one BPUA use case from its diagram: the contracts, the BPU identifiers, the request routes,
    /// the transition and state handler skeletons and the assembly attributes
    /// </summary>
    /// <remarks>The generator owns the files that only express the diagram and rewrites them on every run. Files that hold behaviour
    /// (the activities of the transition handlers and the state handlers) are written once as a starting version and then belong to the
    /// developer.</remarks>
    public sealed partial class UseCaseCodeGenerator
    {
        #region Fields
        /// <summary>
        /// The application layers in the order a request travels through them
        /// </summary>
        static readonly string[] LayerOrder = new string[] { "SL", "BL", "DPL", "DAL" };

        /// <summary>
        /// The folder of every project that holds the files the generator owns; nobody edits them and the generator deletes the ones it no longer produces
        /// </summary>
        public const string GeneratedFolderName = "Generated";

        /// <summary>
        /// The folder of every project that holds the developer's files; the generator only writes a starting version of a missing activity there
        /// </summary>
        public const string ManuallyAddedFolderName = "ManuallyAdded";

        /// <summary>
        /// The diagram the code is generated from
        /// </summary>
        readonly BpuaDiagram _diagram;

        /// <summary>
        /// The generated files
        /// </summary>
        readonly List<GeneratedFile> _files;

        /// <summary>
        /// The path of the solution folder relative to the use case folder, for example ..\..; the framework projects and the shared
        /// build settings are there
        /// </summary>
        readonly string _solutionFolderRelativePath;

        /// <summary>
        /// The transitions of the use case as pipelines of layer handlers: the framework initialization transition and the transitions of the diagram
        /// </summary>
        readonly List<PipelineTransition> _transitions;
        #endregion

        #region Constructors
        /// <summary>
        /// Creates a generator for one use case diagram
        /// </summary>
        /// <param name="diagram">Use case diagram</param>
        /// <param name="solutionFolderRelativePath">Path of the solution folder relative to the use case folder, for example ..\..</param>
        public UseCaseCodeGenerator(BpuaDiagram diagram, string solutionFolderRelativePath)
        {
            _diagram = diagram;
            _solutionFolderRelativePath = solutionFolderRelativePath;
            _files = new List<GeneratedFile>();
            _transitions = new List<PipelineTransition>();
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Generates all files of the use case
        /// </summary>
        /// <returns>Generated files</returns>
        public List<GeneratedFile> Generate()
        {
            _files.Clear();
            CheckSupportedDiagram();
            BuildPipelineTransitions();

            GenerateBaseContract();
            GenerateLayerContracts();
            GenerateRequestRoutes();
            GenerateTransitionHandlers();
            GenerateStateHandlers();
            GenerateAssemblyAttributes();
            GenerateProjectFiles();

            return _files;
        }
        #endregion

        #region Names
        /// <summary>
        /// Gets the root namespace of the use case, for example BPUA.Account
        /// </summary>
        string RootNamespace
        {
            get
            {
                return _diagram.Metadata.DomainName + "." + _diagram.Metadata.UseCaseName;
            }
        }

        /// <summary>
        /// Gets the namespace of the base contract, for example BPUA.Account.Contracts
        /// </summary>
        string ContractsNamespace
        {
            get
            {
                return RootNamespace + ".Contracts";
            }
        }

        /// <summary>
        /// Gets the use case name, for example Account
        /// </summary>
        string UseCaseName
        {
            get
            {
                return _diagram.Metadata.UseCaseName;
            }
        }

        /// <summary>
        /// Gets the use case name as a constant name, for example ACCOUNT
        /// </summary>
        string UseCaseConstantName
        {
            get
            {
                return NameConverter.ToConstantName(UseCaseName);
            }
        }

        /// <summary>
        /// Gets the use case name as it is written inside a sentence, for example account
        /// </summary>
        string UseCaseText
        {
            get
            {
                return NameConverter.ToLowerCaseWords(UseCaseConstantName);
            }
        }

        /// <summary>
        /// Gets the reference to the domain name constant, for example BPUA.Framework.FA.Abstractions.DomainNames.BPUA
        /// </summary>
        string DomainNameReference
        {
            get
            {
                return "BPUA.Framework.FA.Abstractions.DomainNames." + _diagram.Metadata.DomainName;
            }
        }

        /// <summary>
        /// Gets the name of the request handler class of a transition, the same in every layer
        /// </summary>
        /// <param name="transition">Transition</param>
        /// <returns>The transition name followed by RequestHandler</returns>
        static string GetTransitionHandlerClassName(PipelineTransition transition)
        {
            return NameConverter.ToPascalCase(transition.Name) + "RequestHandler";
        }

        /// <summary>
        /// Gets the name of the state handler class of a state
        /// </summary>
        /// <param name="state">State</param>
        /// <returns>The state name followed by StateHandler</returns>
        static string GetStateHandlerClassName(BpuaDiagramState state)
        {
            return NameConverter.ToPascalCase(state.Name) + "StateHandler";
        }

        /// <summary>
        /// Gets the reference to the constant of a state name: framework states, such as INITIAL, are defined by the framework
        /// </summary>
        /// <param name="stateName">State constant name</param>
        /// <returns>Full reference, for example BPUA.Account.Contracts.StateNames.LOGGED_IN</returns>
        string GetStateNameReference(string stateName)
        {
            if (IsFrameworkName(typeof(BPUA.Framework.FA.Abstractions.StateNames), stateName))
            {
                return "BPUA.Framework.FA.Abstractions.StateNames." + stateName;
            }

            return ContractsNamespace + ".StateNames." + stateName;
        }

        /// <summary>
        /// Gets the reference to the constant of a transition name: framework transitions, such as INITIALIZING_USE_CASE, are defined by the framework
        /// </summary>
        /// <param name="transitionName">Transition constant name</param>
        /// <returns>Full reference, for example BPUA.Account.Contracts.TransitionsNames.LOGGING_IN</returns>
        string GetTransitionNameReference(string transitionName)
        {
            if (IsFrameworkName(typeof(BPUA.Framework.FA.Abstractions.TransitionsNames), transitionName))
            {
                return "BPUA.Framework.FA.Abstractions.TransitionsNames." + transitionName;
            }

            return ContractsNamespace + ".TransitionsNames." + transitionName;
        }

        /// <summary>
        /// Gets the words that describe an application layer, for example business logic
        /// </summary>
        /// <param name="layerName">Application layer name</param>
        /// <returns>Layer description</returns>
        static string GetLayerText(string layerName)
        {
            if (layerName == "SL")
            {
                return "state logic";
            }
            else if (layerName == "BL")
            {
                return "business logic";
            }
            else if (layerName == "DPL")
            {
                return "data processing logic";
            }
            else
            {
                return "data access logic";
            }
        }
        #endregion

        #region Diagram Queries
        /// <summary>
        /// Gets the states of the diagram
        /// </summary>
        /// <returns>States</returns>
        List<BpuaDiagramState> GetStates()
        {
            return _diagram.States;
        }

        /// <summary>
        /// Builds the pipeline of every transition by the BPUA rule: the framework initialization transition passes BL, DPL and DAL and
        /// is called directly; every transition of the diagram passes SL, BL, DPL and DAL and is routed from its source state
        /// </summary>
        void BuildPipelineTransitions()
        {
            _transitions.Clear();

            List<string> initializationLayers = new List<string>();
            initializationLayers.Add("BL");
            initializationLayers.Add("DPL");
            initializationLayers.Add("DAL");
            _transitions.Add(new PipelineTransition(nameof(BPUA.Framework.FA.Abstractions.TransitionsNames.INITIALIZING_USE_CASE), initializationLayers, string.Empty, new List<string>(), false));

            for (int i = 0; i < _diagram.Transitions.Count; i++)
            {
                BpuaDiagramTransition transition = _diagram.Transitions[i];

                List<string> destinationStateNames = new List<string>();
                for (int j = 0; j < transition.ToStateNames.Count; j++)
                {
                    destinationStateNames.Add(GetState(transition.ToStateNames[j], transition.Name).Name);
                }

                List<string> layers = new List<string>(LayerOrder);
                _transitions.Add(new PipelineTransition(transition.Name, layers, GetState(transition.FromStateName, transition.Name).Name, destinationStateNames, true));
            }
        }

        /// <summary>
        /// Gets the transitions that pass through an application layer
        /// </summary>
        /// <param name="layerName">Application layer name</param>
        /// <returns>Transitions</returns>
        List<PipelineTransition> GetTransitionsOfLayer(string layerName)
        {
            List<PipelineTransition> transitions = new List<PipelineTransition>();
            for (int i = 0; i < _transitions.Count; i++)
            {
                PipelineTransition transition = _transitions[i];
                if (transition.LayerNames.Contains(layerName))
                {
                    transitions.Add(transition);
                }
            }

            return transitions;
        }

        /// <summary>
        /// Gets the application layers the use case has: SL when the diagram has states, plus every layer a transition passes through
        /// </summary>
        /// <returns>Application layer names in request order</returns>
        List<string> GetLayers()
        {
            List<string> layers = new List<string>();
            for (int i = 0; i < LayerOrder.Length; i++)
            {
                string layerName = LayerOrder[i];
                bool hasLayer = GetTransitionsOfLayer(layerName).Count > 0;
                if (layerName == "SL" && GetStates().Count > 0)
                {
                    hasLayer = true;
                }

                if (hasLayer)
                {
                    layers.Add(layerName);
                }
            }

            return layers;
        }

        /// <summary>
        /// Determines whether an application layer makes requests, which is when it is followed by another layer in some transition
        /// </summary>
        /// <param name="layerName">Application layer name</param>
        /// <returns>True when the layer makes requests</returns>
        bool MakesRequests(string layerName)
        {
            List<PipelineTransition> transitions = GetTransitionsOfLayer(layerName);
            for (int i = 0; i < transitions.Count; i++)
            {
                PipelineTransition transition = transitions[i];
                if (transition.IsRouted && transition.LayerNames.IndexOf(layerName) < transition.LayerNames.Count - 1)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Gets a state of a transition
        /// </summary>
        /// <param name="stateName">State name</param>
        /// <param name="transitionName">Transition name, for the error message</param>
        /// <returns>State</returns>
        BpuaDiagramState GetState(string stateName, string transitionName)
        {
            for (int i = 0; i < _diagram.States.Count; i++)
            {
                BpuaDiagramState state = _diagram.States[i];
                if (state.Name == stateName)
                {
                    return state;
                }
            }

            throw new InvalidOperationException($"Transition {transitionName} refers to the missing state '{stateName}'.");
        }

        /// <summary>
        /// Determines whether a name is already defined by the framework names class, for example the state INITIAL
        /// </summary>
        /// <param name="frameworkNamesType">Framework names class</param>
        /// <param name="constantName">Constant name</param>
        /// <returns>True when the framework defines the name</returns>
        static bool IsFrameworkName(Type frameworkNamesType, string constantName)
        {
            FieldInfo? fieldInfo = frameworkNamesType.GetField(constantName, BindingFlags.Public | BindingFlags.Static | BindingFlags.FlattenHierarchy);
            return fieldInfo != null;
        }

        /// <summary>
        /// Checks that the diagram uses only what this generator supports
        /// </summary>
        void CheckSupportedDiagram()
        {
            if (!IsFrameworkName(typeof(BPUA.Framework.FA.Abstractions.DomainNames), _diagram.Metadata.DomainName))
            {
                throw new NotSupportedException($"The domain '{_diagram.Metadata.DomainName}' is not defined by BPUA.Framework.FA.Abstractions.DomainNames; other domains are not supported yet.");
            }
        }
        #endregion

        #region File Helpers
        /// <summary>
        /// Adds a generated file, normalizing its line endings to CRLF and ending it with a line break
        /// </summary>
        /// <param name="relativePath">Path relative to the use case folder, with backslashes</param>
        /// <param name="content">File content</param>
        /// <param name="ownership">Ownership</param>
        /// <param name="withByteOrderMark">Whether the file starts with a UTF-8 byte order mark</param>
        void AddFile(string relativePath, string content, GeneratedFileOwnership ownership, bool withByteOrderMark)
        {
            string normalized = content.Replace("\r\n", "\n").Replace("\n", "\r\n");
            if (!normalized.EndsWith("\r\n", StringComparison.Ordinal))
            {
                normalized = normalized + "\r\n";
            }

            _files.Add(new GeneratedFile(relativePath, normalized, ownership, withByteOrderMark));
        }
        #endregion
    }
}
