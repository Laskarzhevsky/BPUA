using BPUA.CodeGeneration.Enums;
using BPUA.CodeGeneration.Model;

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace BPUA.CodeGeneration.Import
{
    /// <summary>
    /// Imports a use case state diagram drawn in Visio (.vsdx) into the diagram model the code generator reads
    /// </summary>
    /// <remarks>
    /// The drawing has one foreground page drawn with the UML activity shapes. An "Initial node" is the initial state of the use case,
    /// an "Action" is a state named by its text, and the one text shape that is neither of these nor a connector or a "Note" is the
    /// title, which names the use case. Every connector is glued at both ends. A connector that carries a name is a transition and
    /// starts at its source state: when it ends at a state the transition always ends there, when it ends at a "Fork node" the
    /// transition is a fork whose destinations are the unnamed connectors leaving that fork node. A state without outgoing
    /// transitions is an exit state. Notes are decoration and are not read. The layout stays in the drawing.
    /// </remarks>
    public sealed class VisioDiagramImporter
    {
        #region Constants
        /// <summary>
        /// Universal name of the master of a state
        /// </summary>
        const string StateMasterName = "Action";

        /// <summary>
        /// Universal name of the master of the initial state
        /// </summary>
        const string InitialStateMasterName = "Initial node";

        /// <summary>
        /// Universal name of the master of a fork
        /// </summary>
        const string ForkMasterName = "Fork node";

        /// <summary>
        /// Universal name of the master of a note, which is decoration
        /// </summary>
        const string NoteMasterName = "Note";

        /// <summary>
        /// Name of the framework initial state
        /// </summary>
        const string InitialStateName = "INITIAL";

        /// <summary>
        /// Namespace of the Visio page and master parts
        /// </summary>
        static readonly XNamespace VisioNamespace = "http://schemas.microsoft.com/office/visio/2012/main";

        /// <summary>
        /// Namespace of the relationship attributes in the Visio parts
        /// </summary>
        static readonly XNamespace RelationshipsNamespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        /// <summary>
        /// Namespace of the package relationship parts
        /// </summary>
        static readonly XNamespace PackageRelationshipsNamespace = "http://schemas.openxmlformats.org/package/2006/relationships";

        /// <summary>
        /// Form of a state or transition name, for example WAITING_FOR_PASSWORD_CHANGE
        /// </summary>
        static readonly Regex ConstantNamePattern = new Regex("^[A-Z][A-Z0-9]*(_[A-Z0-9]+)*$");

        /// <summary>
        /// Form of a use case name, for example Account
        /// </summary>
        static readonly Regex UseCaseNamePattern = new Regex("^[A-Z][A-Za-z0-9]*$");
        #endregion

        #region Public Methods
        /// <summary>
        /// Imports a Visio drawing file
        /// </summary>
        /// <param name="filePath">Path of the .vsdx file</param>
        /// <param name="domainName">Domain name of the use case, which the drawing does not hold</param>
        /// <returns>Diagram model</returns>
        public BpuaDiagram Import(string filePath, string domainName)
        {
            using (FileStream stream = File.OpenRead(filePath))
            {
                return Import(stream, domainName, Path.GetFileName(filePath));
            }
        }

        /// <summary>
        /// Imports a Visio drawing; throws VisioDiagramImportException listing every problem found
        /// </summary>
        /// <param name="stream">Stream of the .vsdx package</param>
        /// <param name="domainName">Domain name of the use case, which the drawing does not hold</param>
        /// <param name="sourceName">Name of the drawing, written into the diagram description</param>
        /// <returns>Diagram model</returns>
        public BpuaDiagram Import(Stream stream, string domainName, string sourceName)
        {
            List<string> problems = new List<string>();
            List<VisioShape> shapes;
            using (ZipArchive archive = new ZipArchive(stream, ZipArchiveMode.Read, true))
            {
                XDocument? page = ReadForegroundPage(archive, problems);
                if (page == null)
                {
                    throw new VisioDiagramImportException(problems);
                }

                shapes = ReadShapes(page, ReadMasterNames(archive));
            }

            BpuaDiagram diagram = BuildDiagram(shapes, domainName, sourceName, problems);
            if (problems.Count > 0)
            {
                throw new VisioDiagramImportException(problems);
            }

            return diagram;
        }
        #endregion

        #region Reading the Package
        /// <summary>
        /// Reads the one foreground page of the drawing
        /// </summary>
        /// <param name="archive">Package</param>
        /// <param name="problems">Problems found</param>
        /// <returns>Page part, or null when the drawing has not exactly one foreground page</returns>
        static XDocument? ReadForegroundPage(ZipArchive archive, List<string> problems)
        {
            XDocument? pages = LoadPart(archive, "visio/pages/pages.xml");
            XDocument? relationships = LoadPart(archive, "visio/pages/_rels/pages.xml.rels");
            if (pages == null || relationships == null)
            {
                problems.Add("The file is not a Visio drawing with pages.");
                return null;
            }

            List<string> pageTargets = new List<string>();
            foreach (XElement pageElement in GetRoot(pages).Elements(VisioNamespace + "Page"))
            {
                if (ReadAttribute(pageElement, "Background") == "1")
                {
                    continue;
                }

                XElement? relationshipElement = pageElement.Element(VisioNamespace + "Rel");
                if (relationshipElement != null)
                {
                    string relationshipId = ReadAttribute(relationshipElement, RelationshipsNamespace + "id");
                    foreach (XElement relationship in GetRoot(relationships).Elements(PackageRelationshipsNamespace + "Relationship"))
                    {
                        if (ReadAttribute(relationship, "Id") == relationshipId)
                        {
                            pageTargets.Add(ReadAttribute(relationship, "Target"));
                        }
                    }
                }
            }

            if (pageTargets.Count != 1)
            {
                problems.Add("The drawing must have exactly one foreground page; it has " + pageTargets.Count + ".");
                return null;
            }

            return LoadPart(archive, "visio/pages/" + pageTargets[0]);
        }

        /// <summary>
        /// Reads the universal names of the masters by master id
        /// </summary>
        /// <param name="archive">Package</param>
        /// <returns>Master names by master id; empty when the drawing has no masters</returns>
        static Dictionary<string, string> ReadMasterNames(ZipArchive archive)
        {
            Dictionary<string, string> masterNames = new Dictionary<string, string>();
            XDocument? masters = LoadPart(archive, "visio/masters/masters.xml");
            if (masters == null)
            {
                return masterNames;
            }

            foreach (XElement master in GetRoot(masters).Elements(VisioNamespace + "Master"))
            {
                masterNames[ReadAttribute(master, "ID")] = ReadAttribute(master, "NameU");
            }

            return masterNames;
        }

        /// <summary>
        /// Reads the top level shapes of a page and the glue of its connectors
        /// </summary>
        /// <param name="page">Page part</param>
        /// <param name="masterNames">Master names by master id</param>
        /// <returns>Shapes in drawing order</returns>
        static List<VisioShape> ReadShapes(XDocument page, Dictionary<string, string> masterNames)
        {
            List<VisioShape> shapes = new List<VisioShape>();
            Dictionary<string, VisioShape> shapesById = new Dictionary<string, VisioShape>();

            XElement? shapesElement = GetRoot(page).Element(VisioNamespace + "Shapes");
            if (shapesElement != null)
            {
                foreach (XElement shapeElement in shapesElement.Elements(VisioNamespace + "Shape"))
                {
                    VisioShape shape = new VisioShape();
                    shape.Id = ReadAttribute(shapeElement, "ID");
                    shape.MasterName = string.Empty;
                    string masterId = ReadAttribute(shapeElement, "Master");
                    if (masterNames.ContainsKey(masterId))
                    {
                        shape.MasterName = masterNames[masterId];
                    }

                    shape.Text = string.Empty;
                    XElement? textElement = shapeElement.Element(VisioNamespace + "Text");
                    if (textElement != null)
                    {
                        shape.Text = string.Join(" ", textElement.Value.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
                    }

                    shape.IsConnector = FindCell(shapeElement, "BeginX") != null;

                    shapes.Add(shape);
                    shapesById[shape.Id] = shape;
                }
            }

            XElement? connectsElement = GetRoot(page).Element(VisioNamespace + "Connects");
            if (connectsElement != null)
            {
                foreach (XElement connect in connectsElement.Elements(VisioNamespace + "Connect"))
                {
                    string fromSheet = ReadAttribute(connect, "FromSheet");
                    string fromCell = ReadAttribute(connect, "FromCell");
                    if (!shapesById.ContainsKey(fromSheet))
                    {
                        continue;
                    }

                    VisioShape connector = shapesById[fromSheet];
                    if (fromCell == "BeginX")
                    {
                        connector.IsConnector = true;
                        connector.BeginShapeId = ReadAttribute(connect, "ToSheet");
                    }
                    else if (fromCell == "EndX")
                    {
                        connector.IsConnector = true;
                        connector.EndShapeId = ReadAttribute(connect, "ToSheet");
                    }
                }
            }

            return shapes;
        }

        /// <summary>
        /// Finds a cell of a shape by its name
        /// </summary>
        /// <param name="shapeElement">Shape element</param>
        /// <param name="cellName">Cell name, for example BeginX</param>
        /// <returns>Cell element, or null</returns>
        static XElement? FindCell(XElement shapeElement, string cellName)
        {
            foreach (XElement cell in shapeElement.Elements(VisioNamespace + "Cell"))
            {
                if (ReadAttribute(cell, "N") == cellName)
                {
                    return cell;
                }
            }

            return null;
        }

        /// <summary>
        /// Loads an XML part of the package
        /// </summary>
        /// <param name="archive">Package</param>
        /// <param name="partPath">Part path inside the package</param>
        /// <returns>Part, or null when the package does not have it</returns>
        static XDocument? LoadPart(ZipArchive archive, string partPath)
        {
            ZipArchiveEntry? entry = archive.GetEntry(partPath);
            if (entry == null)
            {
                return null;
            }

            using (Stream partStream = entry.Open())
            {
                return XDocument.Load(partStream);
            }
        }

        /// <summary>
        /// Gets the root element of a part
        /// </summary>
        /// <param name="part">Part</param>
        /// <returns>Root element</returns>
        static XElement GetRoot(XDocument part)
        {
            if (part.Root == null)
            {
                throw new InvalidDataException("A part of the Visio drawing has no root element.");
            }

            return part.Root;
        }

        /// <summary>
        /// Reads the value of an attribute
        /// </summary>
        /// <param name="element">Element</param>
        /// <param name="attributeName">Attribute name</param>
        /// <returns>Attribute value, or an empty string when the element does not have the attribute</returns>
        static string ReadAttribute(XElement element, XName attributeName)
        {
            XAttribute? attribute = element.Attribute(attributeName);
            if (attribute == null)
            {
                return string.Empty;
            }

            return attribute.Value;
        }
        #endregion

        #region Building the Diagram
        /// <summary>
        /// Builds the diagram model from the shapes of the page
        /// </summary>
        /// <param name="shapes">Shapes of the page</param>
        /// <param name="domainName">Domain name of the use case</param>
        /// <param name="sourceName">Name of the drawing</param>
        /// <param name="problems">Problems found</param>
        /// <returns>Diagram model; incomplete when problems were found</returns>
        static BpuaDiagram BuildDiagram(List<VisioShape> shapes, string domainName, string sourceName, List<string> problems)
        {
            List<VisioShape> titles = new List<VisioShape>();
            List<VisioShape> connectors = new List<VisioShape>();
            List<string> forkShapeIds = new List<string>();
            Dictionary<string, BpuaDiagramState> statesByShapeId = new Dictionary<string, BpuaDiagramState>();
            SortedDictionary<string, BpuaDiagramState> statesByName = new SortedDictionary<string, BpuaDiagramState>(StringComparer.Ordinal);
            BpuaDiagramState? initialState = null;

            for (int i = 0; i < shapes.Count; i++)
            {
                VisioShape shape = shapes[i];
                if (shape.MasterName == InitialStateMasterName)
                {
                    if (initialState != null)
                    {
                        problems.Add("The drawing has more than one initial node.");
                        continue;
                    }

                    initialState = CreateState(InitialStateName, BpuaStateRole.Initial);
                    statesByShapeId[shape.Id] = initialState;
                }
                else if (shape.MasterName == StateMasterName)
                {
                    if (!ConstantNamePattern.IsMatch(shape.Text))
                    {
                        problems.Add("The state " + Describe(shape) + " needs a name such as WAITING_FOR_PASSWORD_CHANGE.");
                    }
                    else if (shape.Text == InitialStateName || statesByName.ContainsKey(shape.Text))
                    {
                        problems.Add("The state name " + shape.Text + " is used more than once.");
                    }
                    else
                    {
                        BpuaDiagramState state = CreateState(shape.Text, BpuaStateRole.Regular);
                        statesByShapeId[shape.Id] = state;
                        statesByName.Add(state.Name, state);
                    }
                }
                else if (shape.MasterName == ForkMasterName)
                {
                    forkShapeIds.Add(shape.Id);
                }
                else if (shape.MasterName == NoteMasterName)
                {
                    continue;
                }
                else if (shape.IsConnector)
                {
                    connectors.Add(shape);
                }
                else if (shape.Text.Length > 0)
                {
                    titles.Add(shape);
                }
            }

            if (initialState == null)
            {
                problems.Add("The drawing has no initial node.");
            }

            BpuaDiagram diagram = new BpuaDiagram();
            diagram.Metadata = CreateMetadata(titles, domainName, sourceName, problems);

            SortedDictionary<string, BpuaDiagramTransition> transitionsByName = new SortedDictionary<string, BpuaDiagramTransition>(StringComparer.Ordinal);
            Dictionary<string, BpuaDiagramTransition> forkTransitions = new Dictionary<string, BpuaDiagramTransition>();
            Dictionary<string, List<BpuaDiagramState>> forkBranches = new Dictionary<string, List<BpuaDiagramState>>();

            for (int i = 0; i < connectors.Count; i++)
            {
                VisioShape connector = connectors[i];
                if (connector.BeginShapeId == null)
                {
                    problems.Add("The connector " + Describe(connector) + " is not glued at its start.");
                    continue;
                }

                if (connector.EndShapeId == null)
                {
                    problems.Add("The connector " + Describe(connector) + " is not glued at its end.");
                    continue;
                }

                bool beginsAtState = statesByShapeId.ContainsKey(connector.BeginShapeId);
                bool beginsAtFork = forkShapeIds.Contains(connector.BeginShapeId);
                bool endsAtState = statesByShapeId.ContainsKey(connector.EndShapeId);
                bool endsAtFork = forkShapeIds.Contains(connector.EndShapeId);

                if (connector.Text.Length == 0)
                {
                    // An unnamed connector is a branch of a fork
                    if (!beginsAtFork)
                    {
                        problems.Add("The connector " + Describe(connector) + " has no transition name; only the branches leaving a fork node are unnamed.");
                    }
                    else if (!endsAtState)
                    {
                        problems.Add("The fork branch " + Describe(connector) + " must end at a state.");
                    }
                    else
                    {
                        if (!forkBranches.ContainsKey(connector.BeginShapeId))
                        {
                            forkBranches.Add(connector.BeginShapeId, new List<BpuaDiagramState>());
                        }

                        forkBranches[connector.BeginShapeId].Add(statesByShapeId[connector.EndShapeId]);
                    }

                    continue;
                }

                if (beginsAtFork)
                {
                    problems.Add("The fork branch " + Describe(connector) + " must not have a name; the name belongs to the connector that enters the fork node.");
                    continue;
                }

                if (!beginsAtState)
                {
                    problems.Add("The transition " + Describe(connector) + " must start at a state.");
                    continue;
                }

                if (!ConstantNamePattern.IsMatch(connector.Text))
                {
                    problems.Add("The transition " + Describe(connector) + " needs a name such as CHANGING_PASSWORD.");
                    continue;
                }

                if (transitionsByName.ContainsKey(connector.Text))
                {
                    problems.Add("The transition name " + connector.Text + " is used more than once.");
                    continue;
                }

                BpuaDiagramTransition transition = new BpuaDiagramTransition();
                transition.Name = connector.Text;
                transition.FromStateName = statesByShapeId[connector.BeginShapeId].Name;

                if (endsAtState)
                {
                    transition.ToStateNames.Add(statesByShapeId[connector.EndShapeId].Name);
                }
                else if (endsAtFork)
                {
                    if (forkTransitions.ContainsKey(connector.EndShapeId))
                    {
                        problems.Add("The fork node entered by " + Describe(connector) + " is entered by more than one transition.");
                        continue;
                    }

                    forkTransitions.Add(connector.EndShapeId, transition);
                }
                else
                {
                    problems.Add("The transition " + Describe(connector) + " must end at a state or at a fork node.");
                    continue;
                }

                transitionsByName.Add(transition.Name, transition);
            }

            for (int i = 0; i < forkShapeIds.Count; i++)
            {
                string forkShapeId = forkShapeIds[i];
                if (!forkTransitions.ContainsKey(forkShapeId))
                {
                    problems.Add("The fork node " + forkShapeId + " is not entered by a named transition.");
                    continue;
                }

                BpuaDiagramTransition transition = forkTransitions[forkShapeId];
                if (!forkBranches.ContainsKey(forkShapeId))
                {
                    problems.Add("The fork node of the transition " + transition.Name + " has no branches.");
                    continue;
                }

                AddForkDestinations(transition, forkBranches[forkShapeId], problems);
            }

            if (initialState != null)
            {
                diagram.States.Add(initialState);
            }

            foreach (KeyValuePair<string, BpuaDiagramState> state in statesByName)
            {
                if (!HasOutgoingTransition(state.Value, transitionsByName))
                {
                    state.Value.StateRole = BpuaStateRole.Exit;
                }

                diagram.States.Add(state.Value);
            }

            foreach (KeyValuePair<string, BpuaDiagramTransition> transition in transitionsByName)
            {
                diagram.Transitions.Add(transition.Value);
            }

            return diagram;
        }

        /// <summary>
        /// Creates the diagram metadata from the title of the drawing
        /// </summary>
        /// <param name="titles">Text shapes that are neither states nor connectors nor notes</param>
        /// <param name="domainName">Domain name of the use case</param>
        /// <param name="sourceName">Name of the drawing</param>
        /// <param name="problems">Problems found</param>
        /// <returns>Diagram metadata</returns>
        static BpuaDiagramMetadata CreateMetadata(List<VisioShape> titles, string domainName, string sourceName, List<string> problems)
        {
            BpuaDiagramMetadata metadata = new BpuaDiagramMetadata();
            if (titles.Count != 1)
            {
                List<string> texts = new List<string>();
                for (int i = 0; i < titles.Count; i++)
                {
                    texts.Add(Describe(titles[i]));
                }

                problems.Add("The drawing needs exactly one title shape that names the use case; it has " + titles.Count + ": " + string.Join(", ", texts) + ".");
                return metadata;
            }

            string useCaseName = titles[0].Text;
            if (!UseCaseNamePattern.IsMatch(useCaseName))
            {
                problems.Add("The title " + Describe(titles[0]) + " must be a use case name such as Account.");
                return metadata;
            }

            metadata.DomainName = domainName;
            metadata.UseCaseName = useCaseName;
            metadata.Description = "Imported from " + sourceName + ". Change the drawing and import it again instead of editing this file.";
            return metadata;
        }

        /// <summary>
        /// Adds the destinations of a fork: the source state first, because the process stays there until business logic decides,
        /// then the other destinations by name
        /// </summary>
        /// <param name="transition">Fork transition</param>
        /// <param name="branches">Destination states of the branches leaving the fork node</param>
        /// <param name="problems">Problems found</param>
        static void AddForkDestinations(BpuaDiagramTransition transition, List<BpuaDiagramState> branches, List<string> problems)
        {
            SortedSet<string> otherDestinations = new SortedSet<string>(StringComparer.Ordinal);
            bool staysInSourceState = false;
            for (int i = 0; i < branches.Count; i++)
            {
                BpuaDiagramState destination = branches[i];
                if (destination.Name == transition.FromStateName)
                {
                    if (staysInSourceState)
                    {
                        problems.Add("The fork " + transition.Name + " has more than one branch to " + destination.Name + ".");
                    }

                    staysInSourceState = true;
                }
                else if (otherDestinations.Contains(destination.Name))
                {
                    problems.Add("The fork " + transition.Name + " has more than one branch to " + destination.Name + ".");
                }
                else
                {
                    otherDestinations.Add(destination.Name);
                }
            }

            if (staysInSourceState)
            {
                transition.ToStateNames.Add(transition.FromStateName);
            }

            foreach (string destinationName in otherDestinations)
            {
                transition.ToStateNames.Add(destinationName);
            }
        }

        /// <summary>
        /// Tells whether a state is the source of any transition
        /// </summary>
        /// <param name="state">State</param>
        /// <param name="transitionsByName">Transitions</param>
        /// <returns>True when a transition starts at the state</returns>
        static bool HasOutgoingTransition(BpuaDiagramState state, SortedDictionary<string, BpuaDiagramTransition> transitionsByName)
        {
            foreach (KeyValuePair<string, BpuaDiagramTransition> transition in transitionsByName)
            {
                if (transition.Value.FromStateName == state.Name)
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>
        /// Creates a state; the layout stays in the drawing
        /// </summary>
        /// <param name="name">State name</param>
        /// <param name="role">State role</param>
        /// <returns>State</returns>
        static BpuaDiagramState CreateState(string name, BpuaStateRole role)
        {
            BpuaDiagramState state = new BpuaDiagramState();
            state.Name = name;
            state.StateRole = role;
            return state;
        }

        /// <summary>
        /// Describes a shape in a problem message by its Visio shape id and text
        /// </summary>
        /// <param name="shape">Shape</param>
        /// <returns>Description, for example 39 'CHANGING_PASSWORD'</returns>
        static string Describe(VisioShape shape)
        {
            if (shape.Text.Length == 0)
            {
                return "(shape " + shape.Id + ")";
            }

            return "'" + shape.Text + "' (shape " + shape.Id + ")";
        }
        #endregion

        #region Nested Types
        /// <summary>
        /// A top level shape of the page
        /// </summary>
        sealed class VisioShape
        {
            /// <summary>
            /// Gets or sets the Visio shape id
            /// </summary>
            public string Id { get; set; } = string.Empty;

            /// <summary>
            /// Gets or sets the universal name of the master, or an empty string
            /// </summary>
            public string MasterName { get; set; } = string.Empty;

            /// <summary>
            /// Gets or sets the text with whitespace collapsed
            /// </summary>
            public string Text { get; set; } = string.Empty;

            /// <summary>
            /// Gets or sets a value telling whether the shape is a connector
            /// </summary>
            public bool IsConnector { get; set; }

            /// <summary>
            /// Gets or sets the id of the shape the connector start is glued to, or null
            /// </summary>
            public string? BeginShapeId { get; set; }

            /// <summary>
            /// Gets or sets the id of the shape the connector end is glued to, or null
            /// </summary>
            public string? EndShapeId { get; set; }
        }
        #endregion
    }
}
