using BPUA.CodeGeneration.Enums;
using BPUA.CodeGeneration.Model;
using System.Collections.Generic;

namespace BPUA.CodeGeneration.Validation
{
    /// <summary>
    /// Performs structural validation of a BPUA diagram model.
    /// This validator intentionally validates only model-level rules, not generated code correctness.
    /// </summary>
    public sealed class BpuaDiagramValidator
    {
        #region Public Methods

        public BpuaDiagramValidationResult Validate(BpuaDiagram diagram)
        {
            BpuaDiagramValidationResult result = new BpuaDiagramValidationResult();

            if (diagram == null)
            {
                result.AddMessage(BpuaValidationSeverity.Error, "DIAGRAM_NULL", "Diagram is missing.", string.Empty);
                return result;
            }

            ValidateMetadata(diagram, result);
            ValidateStates(diagram, result);
            ValidateTransitions(diagram, result);

            return result;
        }

        #endregion

        #region Private Methods

        private void ValidateMetadata(BpuaDiagram diagram, BpuaDiagramValidationResult result)
        {
            if (diagram.Metadata == null)
            {
                result.AddMessage(BpuaValidationSeverity.Error, "METADATA_MISSING", "Diagram metadata is missing.", string.Empty);
                return;
            }

            // Both names make up the generated namespaces and project names, so neither may be missing
            if (string.IsNullOrWhiteSpace(diagram.Metadata.DomainName) == true)
            {
                result.AddMessage(BpuaValidationSeverity.Error, "DOMAIN_NAME_MISSING", "Domain name is missing.", string.Empty);
            }

            if (string.IsNullOrWhiteSpace(diagram.Metadata.UseCaseName) == true)
            {
                result.AddMessage(BpuaValidationSeverity.Error, "USE_CASE_NAME_MISSING", "Use case name is missing.", string.Empty);
            }
        }

        private void ValidateStates(BpuaDiagram diagram, BpuaDiagramValidationResult result)
        {
            Dictionary<string, int> names = new Dictionary<string, int>();
            int initialStateCount = 0;
            int index = 0;

            if (diagram.States == null)
            {
                result.AddMessage(BpuaValidationSeverity.Error, "STATES_MISSING", "Diagram states collection is missing.", string.Empty);
                return;
            }

            while (index < diagram.States.Count)
            {
                BpuaDiagramState state = diagram.States[index];

                if (state == null)
                {
                    result.AddMessage(BpuaValidationSeverity.Error, "STATE_NULL", "State is missing.", string.Empty);
                    index = index + 1;
                    continue;
                }

                if (string.IsNullOrWhiteSpace(state.Name) == true)
                {
                    result.AddMessage(BpuaValidationSeverity.Error, "STATE_NAME_MISSING", "State name is missing.", string.Empty);
                }
                else
                {
                    if (names.ContainsKey(state.Name) == true)
                    {
                        result.AddMessage(BpuaValidationSeverity.Error, "STATE_NAME_DUPLICATE", "Duplicate state name exists.", state.Name);
                    }
                    else
                    {
                        names.Add(state.Name, 1);
                    }
                }

                if (state.StateRole == BpuaStateRole.Initial)
                {
                    initialStateCount = initialStateCount + 1;
                }

                index = index + 1;
            }

            // The framework loads and initializes a use case on demand, so the diagram starts at its initial state. How other use
            // cases may enter this one is a matter of public entries, which are marked on transitions.
            if (initialStateCount > 1)
            {
                result.AddMessage(BpuaValidationSeverity.Error, "INITIAL_STATE_MULTIPLE", "More than one initial state is defined.", string.Empty);
            }
        }

        private void ValidateTransitions(BpuaDiagram diagram, BpuaDiagramValidationResult result)
        {
            Dictionary<string, int> stateNames = new Dictionary<string, int>();
            Dictionary<string, int> transitionNames = new Dictionary<string, int>();
            int index = 0;

            if (diagram.Transitions == null)
            {
                result.AddMessage(BpuaValidationSeverity.Error, "TRANSITIONS_MISSING", "Diagram transitions collection is missing.", string.Empty);
                return;
            }

            if (diagram.States != null)
            {
                while (index < diagram.States.Count)
                {
                    BpuaDiagramState state = diagram.States[index];
                    if (state != null && string.IsNullOrWhiteSpace(state.Name) == false && stateNames.ContainsKey(state.Name) == false)
                    {
                        stateNames.Add(state.Name, 1);
                    }

                    index = index + 1;
                }
            }

            index = 0;
            while (index < diagram.Transitions.Count)
            {
                BpuaDiagramTransition transition = diagram.Transitions[index];

                if (transition == null)
                {
                    result.AddMessage(BpuaValidationSeverity.Error, "TRANSITION_NULL", "Transition is missing.", string.Empty);
                    index = index + 1;
                    continue;
                }

                if (string.IsNullOrWhiteSpace(transition.Name) == true)
                {
                    result.AddMessage(BpuaValidationSeverity.Error, "TRANSITION_NAME_MISSING", "Transition name is missing.", string.Empty);
                }
                else
                {
                    if (transitionNames.ContainsKey(transition.Name) == true)
                    {
                        result.AddMessage(BpuaValidationSeverity.Error, "TRANSITION_NAME_DUPLICATE", "Duplicate transition name exists.", transition.Name);
                    }
                    else
                    {
                        transitionNames.Add(transition.Name, 1);
                    }
                }

                if (string.IsNullOrWhiteSpace(transition.FromStateName) == true)
                {
                    result.AddMessage(BpuaValidationSeverity.Error, "TRANSITION_FROM_MISSING", "Transition source state name is missing.", transition.Name);
                }
                else
                {
                    if (stateNames.ContainsKey(transition.FromStateName) == false)
                    {
                        result.AddMessage(BpuaValidationSeverity.Error, "TRANSITION_FROM_NOT_FOUND", "Transition source state does not exist.", transition.Name);
                    }
                }

                ValidateDestinations(transition, stateNames, result);

                index = index + 1;
            }
        }

        /// <summary>
        /// Checks the destination states of a transition: at least one, each existing and named once. A fork, which has several
        /// destinations, stays in its source state until business logic decides otherwise, so the source state should be one of them.
        /// </summary>
        /// <param name="transition">Transition</param>
        /// <param name="stateNames">Names of the diagram states</param>
        /// <param name="result">Validation result</param>
        private void ValidateDestinations(BpuaDiagramTransition transition, Dictionary<string, int> stateNames, BpuaDiagramValidationResult result)
        {
            if (transition.ToStateNames == null || transition.ToStateNames.Count == 0)
            {
                result.AddMessage(BpuaValidationSeverity.Error, "TRANSITION_TO_MISSING", "Transition target state name is missing.", transition.Name);
                return;
            }

            List<string> checkedStateNames = new List<string>();
            int index = 0;
            while (index < transition.ToStateNames.Count)
            {
                string toStateName = transition.ToStateNames[index];
                if (string.IsNullOrWhiteSpace(toStateName) == true)
                {
                    result.AddMessage(BpuaValidationSeverity.Error, "TRANSITION_TO_MISSING", "Transition target state name is missing.", transition.Name);
                }
                else if (stateNames.ContainsKey(toStateName) == false)
                {
                    result.AddMessage(BpuaValidationSeverity.Error, "TRANSITION_TO_NOT_FOUND", "Transition target state does not exist.", transition.Name);
                }
                else if (checkedStateNames.Contains(toStateName) == true)
                {
                    result.AddMessage(BpuaValidationSeverity.Error, "TRANSITION_TO_DUPLICATE", "Transition names the same target state twice.", transition.Name);
                }

                checkedStateNames.Add(toStateName);
                index = index + 1;
            }

            if (transition.ToStateNames.Count > 1 && transition.ToStateNames.Contains(transition.FromStateName) == false)
            {
                result.AddMessage(BpuaValidationSeverity.Warning, "FORK_WITHOUT_SOURCE_STATE", "The fork does not list its source state among its destinations, although it stays there until business logic decides.", transition.Name);
            }
        }

        #endregion
    }
}
