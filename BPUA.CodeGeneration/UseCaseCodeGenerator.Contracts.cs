using BPUA.DiagramModel.Model;

using System;
using System.Collections.Generic;
using System.Text;

namespace BPUA.CodeGeneration
{
    public sealed partial class UseCaseCodeGenerator
    {
        #region Base Contract
        /// <summary>
        /// Generates the base contract: the use case name, the state names and the transition names
        /// </summary>
        void GenerateBaseContract()
        {
            string project = ContractsNamespace;

            AddFile(project + "\\UseCaseName.cs", $$"""
namespace {{ContractsNamespace}}
{
    /// <summary>
    /// Defines {{UseCaseName}} use case name
    /// </summary>
    public class UseCaseName : BPUA.Framework.FA.Abstractions.UseCaseNames
    {
        /// <summary>
        /// {{UseCaseName}} use case name
        /// </summary>
        public const string {{UseCaseConstantName}} = "{{UseCaseName}}";
    }
}
""", GeneratedFileOwnership.Owned, true);

            List<string> stateNames = new List<string>();
            List<BpuaDiagramNode> states = GetStates();
            for (int i = 0; i < states.Count; i++)
            {
                if (!IsFrameworkName(typeof(BPUA.Framework.FA.Abstractions.StateNames), states[i].Name))
                {
                    stateNames.Add(states[i].Name);
                }
            }

            List<string> transitionNames = new List<string>();
            for (int i = 0; i < _diagram.Transitions.Count; i++)
            {
                if (!IsFrameworkName(typeof(BPUA.Framework.FA.Abstractions.TransitionsNames), _diagram.Transitions[i].Name))
                {
                    transitionNames.Add(_diagram.Transitions[i].Name);
                }
            }

            AddFile(project + "\\StateNames.cs", CreateNamesClass("StateNames", "state", stateNames), GeneratedFileOwnership.Owned, true);
            AddFile(project + "\\TransitionsNames.cs", CreateNamesClass("TransitionsNames", "transition", transitionNames), GeneratedFileOwnership.Owned, true);
        }

        /// <summary>
        /// Creates a class of name constants that derives from the framework class of the same name
        /// </summary>
        /// <param name="className">Class name, for example StateNames</param>
        /// <param name="kind">Kind of name used in the comments, for example state</param>
        /// <param name="constantNames">Constant names</param>
        /// <returns>File content</returns>
        string CreateNamesClass(string className, string kind, List<string> constantNames)
        {
            constantNames.Sort(StringComparer.Ordinal);

            StringBuilder members = new StringBuilder();
            for (int i = 0; i < constantNames.Count; i++)
            {
                string constantName = constantNames[i];
                if (i > 0)
                {
                    members.Append("\n");
                }

                members.Append($$"""
        /// <summary>
        /// Defines {{NameConverter.ToLowerCaseWords(constantName)}} {{kind}} name
        /// </summary>
        public static string {{constantName}} = "{{NameConverter.ToPascalCase(constantName)}}";

""");
            }

            return $$"""
namespace {{ContractsNamespace}}
{
    /// <summary>
    /// Defines {{kind}} names
    /// </summary>
    public class {{className}} : BPUA.Framework.FA.Abstractions.{{className}}
    {
{{members.ToString().TrimEnd('\r', '\n')}}
    }
}
""";
        }
        #endregion

        #region Layer Contracts
        /// <summary>
        /// Generates the contract of each application layer: its BPU identifiers and the names of the requests it makes
        /// </summary>
        void GenerateLayerContracts()
        {
            List<string> layers = GetLayers();
            for (int i = 0; i < layers.Count; i++)
            {
                string layerName = layers[i];
                string project = ContractsNamespace + "." + layerName;
                string layerNamespace = ContractsNamespace + "." + layerName;

                AddFile(project + "\\BpuIdentifiers.cs", $$"""
namespace {{layerNamespace}}
{
    /// <summary>
    /// Defines the BPU identifiers of the {{GetLayerText(layerName)}} layer of the {{UseCaseText}} use case
    /// </summary>
    /// <remarks>One file per identifier lives in the BpuIdentifiers folder. Each {{layerName}} service points to its identifier through its static IBpuService.ServiceIdentifier property; the boot checks the identifier against the BpuaDomain, BpuaUseCase and BpuaApplicationLayer attributes of the service assembly.</remarks>
    public static partial class BpuIdentifiers
    {
    }
}
""", GeneratedFileOwnership.Owned, true);

                if (MakesRequests(layerName))
                {
                    AddFile(project + "\\RequestNames.cs", $$"""
namespace {{layerNamespace}}
{
    /// <summary>
    /// Defines the names of the requests the {{GetLayerText(layerName)}} layer of the {{UseCaseText}} use case makes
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
""", GeneratedFileOwnership.Owned, true);
                }

                if (layerName == "SL")
                {
                    List<BpuaDiagramNode> states = GetStates();
                    for (int j = 0; j < states.Count; j++)
                    {
                        string pascalName = NameConverter.ToPascalCase(states[j].Name);
                        string stateNamesClass = ContractsNamespace + ".StateNames";
                        if (IsFrameworkName(typeof(BPUA.Framework.FA.Abstractions.StateNames), states[j].Name))
                        {
                            stateNamesClass = "BPUA.Framework.FA.Abstractions.StateNames";
                        }

                        AddIdentifierFile(project, layerName, pascalName, "StateName = " + stateNamesClass + "." + states[j].Name);
                    }
                }
                else
                {
                    List<BpuaDiagramTransition> transitions = GetTransitionsOfLayer(layerName);
                    for (int j = 0; j < transitions.Count; j++)
                    {
                        string pascalName = NameConverter.ToPascalCase(transitions[j].Name);
                        string transitionsNamesClass = ContractsNamespace + ".TransitionsNames";
                        if (IsFrameworkName(typeof(BPUA.Framework.FA.Abstractions.TransitionsNames), transitions[j].Name))
                        {
                            transitionsNamesClass = "BPUA.Framework.FA.Abstractions.TransitionsNames";
                        }

                        AddIdentifierFile(project, layerName, pascalName, "TransitionName = " + transitionsNamesClass + "." + transitions[j].Name);
                    }
                }
            }
        }

        /// <summary>
        /// Adds the file of one BPU identifier
        /// </summary>
        /// <param name="project">Layer contract project folder</param>
        /// <param name="layerName">Application layer name</param>
        /// <param name="pascalName">Identifier name, for example Registering</param>
        /// <param name="lastAssignment">The assignment of the state or transition name, without the target object</param>
        void AddIdentifierFile(string project, string layerName, string pascalName, string lastAssignment)
        {
            AddFile(project + "\\BpuIdentifiers\\" + pascalName + ".cs", $$"""
using BPUA.Framework.FA.Abstractions;

namespace {{ContractsNamespace}}.{{layerName}}
{
    /// <summary>
    /// Defines {{pascalName}} BPU identifier
    /// </summary>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
        /// <summary>
        /// Gets {{pascalName}} BPU identifier
        /// </summary>
        public static IBpuIdentifier {{pascalName}}
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = {{DomainNameReference}};
                bpuIdentifier.UseCaseName = {{ContractsNamespace}}.UseCaseName.{{UseCaseConstantName}};
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.{{layerName}};
                bpuIdentifier.{{lastAssignment}};

                return bpuIdentifier;
            }
        }
        #endregion
    }
}
""", GeneratedFileOwnership.Owned, true);
        }
        #endregion
    }
}
