using BPUA.CodeGeneration.Model;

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
            string generatedFolder = ContractsNamespace + "\\" + GeneratedFolderName;

            AddFile(generatedFolder + "\\UseCaseName.cs", $$"""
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
            List<BpuaDiagramState> states = GetStates();
            for (int i = 0; i < states.Count; i++)
            {
                if (!IsFrameworkName(typeof(BPUA.Framework.FA.Abstractions.StateNames), states[i].Name))
                {
                    stateNames.Add(states[i].Name);
                }
            }

            List<string> transitionNames = new List<string>();
            for (int i = 0; i < _transitions.Count; i++)
            {
                if (!IsFrameworkName(typeof(BPUA.Framework.FA.Abstractions.TransitionsNames), _transitions[i].Name))
                {
                    transitionNames.Add(_transitions[i].Name);
                }
            }

            AddFile(generatedFolder + "\\StateNames.cs", CreateNamesClass("StateNames", "state", stateNames), GeneratedFileOwnership.Owned, true);
            AddFile(generatedFolder + "\\TransitionsNames.cs", CreateNamesClass("TransitionsNames", "transition", transitionNames), GeneratedFileOwnership.Owned, true);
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
                string generatedFolder = ContractsNamespace + "." + layerName + "\\" + GeneratedFolderName;
                string layerNamespace = ContractsNamespace + "." + layerName;

                AddFile(generatedFolder + "\\BpuIdentifiers.cs", CreateBpuIdentifiersClass(layerName), GeneratedFileOwnership.Owned, true);

                if (MakesRequests(layerName))
                {
                    AddFile(generatedFolder + "\\RequestNames.cs", $$"""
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
            }
        }

        /// <summary>
        /// Creates the BPU identifiers of one application layer, sorted by name: one per state in SL, one per transition in the other layers
        /// </summary>
        /// <param name="layerName">Application layer name</param>
        /// <returns>File content</returns>
        string CreateBpuIdentifiersClass(string layerName)
        {
            SortedDictionary<string, string> assignments = new SortedDictionary<string, string>(StringComparer.Ordinal);
            if (layerName == "SL")
            {
                List<BpuaDiagramState> states = GetStates();
                for (int i = 0; i < states.Count; i++)
                {
                    assignments.Add(NameConverter.ToPascalCase(states[i].Name), "StateName = " + GetStateNameReference(states[i].Name));
                }
            }
            else
            {
                List<PipelineTransition> transitions = GetTransitionsOfLayer(layerName);
                for (int i = 0; i < transitions.Count; i++)
                {
                    assignments.Add(NameConverter.ToPascalCase(transitions[i].Name), "TransitionName = " + GetTransitionNameReference(transitions[i].Name));
                }
            }

            StringBuilder properties = new StringBuilder();
            foreach (KeyValuePair<string, string> assignment in assignments)
            {
                if (properties.Length > 0)
                {
                    properties.Append("\n");
                }

                properties.Append($$"""
        /// <summary>
        /// Gets {{assignment.Key}} BPU identifier
        /// </summary>
        public static IBpuIdentifier {{assignment.Key}}
        {
            get
            {
                BpuIdentifier bpuIdentifier = new BpuIdentifier();

                bpuIdentifier.DomainName = {{DomainNameReference}};
                bpuIdentifier.UseCaseName = {{ContractsNamespace}}.UseCaseName.{{UseCaseConstantName}};
                bpuIdentifier.ApplicationLayerName = BPUA.Framework.FA.Abstractions.ApplicationLayersNames.{{layerName}};
                bpuIdentifier.{{assignment.Value}};

                return bpuIdentifier;
            }
        }

""");
            }

            return $$"""
using BPUA.Framework.FA.Abstractions;

namespace {{ContractsNamespace}}.{{layerName}}
{
    /// <summary>
    /// Defines the BPU identifiers of the {{GetLayerText(layerName)}} layer of the {{UseCaseText}} use case
    /// </summary>
    /// <remarks>Each {{layerName}} service points to its identifier through its static IBpuService.ServiceIdentifier property; the boot checks the identifier against the BpuaDomain, BpuaUseCase and BpuaApplicationLayer attributes of the service assembly. Identifiers the diagram does not define are added in a part of the class in the ManuallyAdded folder.</remarks>
    public static partial class BpuIdentifiers
    {
        #region Public Properties
{{properties.ToString().TrimEnd('\r', '\n')}}
        #endregion
    }
}
""";
        }
        #endregion
    }
}
