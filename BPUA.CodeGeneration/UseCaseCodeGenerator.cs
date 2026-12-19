using BPUA.DiagramModel.Enums;
using BPUA.DiagramModel.Extensions;
using BPUA.DiagramModel.Model;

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
        /// The diagram the code is generated from
        /// </summary>
        readonly BpuaDiagram _diagram;

        /// <summary>
        /// The generated files
        /// </summary>
        readonly List<GeneratedFile> _files;
        #endregion

        #region Constructors
        /// <summary>
        /// Creates a generator for one use case diagram
        /// </summary>
        /// <param name="diagram">Use case diagram</param>
        public UseCaseCodeGenerator(BpuaDiagram diagram)
        {
            _diagram = diagram;
            _files = new List<GeneratedFile>();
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

            GenerateBaseContract();
            GenerateLayerContracts();
            GenerateRequestRoutes();
            GenerateTransitionHandlers();
            GenerateStateHandlers();
            GenerateAssemblyAttributes();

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
                return _diagram.Metadata.RootNamespace;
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
        /// Gets the name of the class that names a transition handler of a transition
        /// </summary>
        /// <param name="transition">Transition</param>
        /// <returns>Handler class name, by default the transition name followed by RequestHandler</returns>
        static string GetTransitionHandlerClassName(BpuaDiagramTransition transition)
        {
            if (string.IsNullOrWhiteSpace(transition.HandlerClassName))
            {
                return NameConverter.ToPascalCase(transition.Name) + "RequestHandler";
            }

            return transition.HandlerClassName;
        }

        /// <summary>
        /// Gets the name of the state handler class of a state
        /// </summary>
        /// <param name="state">State node</param>
        /// <returns>Handler class name, by default the state name followed by StateHandler</returns>
        static string GetStateHandlerClassName(BpuaDiagramNode state)
        {
            if (string.IsNullOrWhiteSpace(state.HandlerClassName))
            {
                return NameConverter.ToPascalCase(state.Name) + "StateHandler";
            }

            return state.HandlerClassName;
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
        /// Gets the state nodes of the diagram
        /// </summary>
        /// <returns>State nodes</returns>
        List<BpuaDiagramNode> GetStates()
        {
            List<BpuaDiagramNode> states = new List<BpuaDiagramNode>();
            for (int i = 0; i < _diagram.Nodes.Count; i++)
            {
                BpuaDiagramNode node = _diagram.Nodes[i];
                if (node.NodeType == BpuaDiagramNodeType.State)
                {
                    states.Add(node);
                }
            }

            return states;
        }

        /// <summary>
        /// Gets the transitions that pass through an application layer
        /// </summary>
        /// <param name="layerName">Application layer name</param>
        /// <returns>Transitions</returns>
        List<BpuaDiagramTransition> GetTransitionsOfLayer(string layerName)
        {
            List<BpuaDiagramTransition> transitions = new List<BpuaDiagramTransition>();
            for (int i = 0; i < _diagram.Transitions.Count; i++)
            {
                BpuaDiagramTransition transition = _diagram.Transitions[i];
                if (transition.ApplicationLayerNames.Contains(layerName))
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
            List<BpuaDiagramTransition> transitions = GetTransitionsOfLayer(layerName);
            for (int i = 0; i < transitions.Count; i++)
            {
                List<string> column = transitions[i].ApplicationLayerNames;
                if (column.IndexOf(layerName) < column.Count - 1)
                {
                    return true;
                }
            }

            return layerName == "SL" && GetTransitionsOfLayer("SL").Count > 0;
        }

        /// <summary>
        /// Determines whether a transition gets request routes. An initialization transition gets none: the framework activates a use
        /// case by calling the initialization transition handler of each layer directly.
        /// </summary>
        /// <param name="transition">Transition</param>
        /// <returns>True when the transition has a route for each hop of its column</returns>
        static bool HasRequestRoutes(BpuaDiagramTransition transition)
        {
            if (transition.TransitionType == BpuaTransitionType.Initialization)
            {
                return false;
            }

            return transition.ApplicationLayerNames.Count > 1;
        }

        /// <summary>
        /// Gets the source state of a transition
        /// </summary>
        /// <param name="transition">Transition</param>
        /// <returns>Source state node</returns>
        BpuaDiagramNode GetSourceState(BpuaDiagramTransition transition)
        {
            BpuaDiagramNode node = _diagram.FindNodeById(transition.FromNodeId);
            if (node == null)
            {
                throw new InvalidOperationException($"Transition {transition.Name} has no source state.");
            }

            return node;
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

            for (int i = 0; i < _diagram.Transitions.Count; i++)
            {
                BpuaDiagramTransition transition = _diagram.Transitions[i];
                if (HasRequestRoutes(transition) && string.IsNullOrWhiteSpace(transition.DataContractName))
                {
                    throw new NotSupportedException($"Transition {transition.Name} has request routes but no data contract name.");
                }
            }
        }
        #endregion

        #region File Helpers
        /// <summary>
        /// Adds a generated file, normalizing its line endings to CRLF and ending it with a line break
        /// </summary>
        /// <param name="relativePath">Path relative to the solution folder, with backslashes</param>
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
