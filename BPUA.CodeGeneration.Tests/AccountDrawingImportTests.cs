using BPUA.CodeGeneration.Enums;
using BPUA.CodeGeneration.Import;
using BPUA.CodeGeneration.Model;

using Microsoft.VisualStudio.TestTools.UnitTesting;

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using System.Xml.Linq;

namespace BPUA.CodeGeneration.Tests
{
    /// <summary>
    /// Proves that the Account diagram is exactly what its Visio drawing imports to, and that a drawing the importer cannot read
    /// without guessing is rejected with a message naming the shape
    /// </summary>
    [TestClass]
    public sealed class AccountDrawingImportTests
    {
        #region Constants
        /// <summary>
        /// Namespace of the Visio page part
        /// </summary>
        static readonly XNamespace VisioNamespace = "http://schemas.microsoft.com/office/visio/2012/main";
        #endregion

        #region Tests
        /// <summary>
        /// The committed Account diagram holds exactly the imported bytes
        /// </summary>
        [TestMethod]
        public void AccountDiagramMatchesDrawing()
        {
            string solutionFolder = AccountCodeGenerationTests.FindSolutionFolder();
            BpuaDiagram diagram = new VisioDiagramImporter().Import(GetDrawingPath(solutionFolder), "BPUA");

            string expectedText = DiagramFileText.Create(diagram);
            string actualText = File.ReadAllText(Path.Combine(solutionFolder, "UseCaseDiagrams", "Account", "Generated", "Account.json"));

            Assert.AreEqual(expectedText, actualText, "Import again with: dotnet run --project BPUA.CodeGeneration -- import UseCaseDiagrams\\Account BPUA");
        }

        /// <summary>
        /// The importer reads the roles and the fork destinations from the shapes: the source state of a fork comes first, because
        /// the process stays there until business logic decides, and a state without outgoing transitions is an exit state
        /// </summary>
        [TestMethod]
        public void RolesAndForksAreReadFromShapes()
        {
            BpuaDiagram diagram = new VisioDiagramImporter().Import(GetDrawingPath(AccountCodeGenerationTests.FindSolutionFolder()), "BPUA");

            Assert.AreEqual("Account", diagram.Metadata.UseCaseName);
            Assert.AreEqual(BpuaStateRole.Initial, FindState(diagram, "INITIAL").StateRole);
            Assert.AreEqual(BpuaStateRole.Exit, FindState(diagram, "LOGGED_IN").StateRole);
            Assert.AreEqual(BpuaStateRole.Exit, FindState(diagram, "REGISTERED").StateRole);
            Assert.AreEqual(BpuaStateRole.Regular, FindState(diagram, "WAITING_FOR_PASSWORD_CHANGE").StateRole);

            BpuaDiagramTransition loggingIn = FindTransition(diagram, "LOGGING_IN");
            Assert.AreEqual("INITIAL", loggingIn.FromStateName);
            CollectionAssert.AreEqual(new List<string> { "INITIAL", "LOGGED_IN" }, loggingIn.ToStateNames);

            BpuaDiagramTransition switching = FindTransition(diagram, "SWITCHING_TO_PASSWORD_CHANGE");
            CollectionAssert.AreEqual(new List<string> { "WAITING_FOR_PASSWORD_CHANGE" }, switching.ToStateNames);
        }

        /// <summary>
        /// A connector that is not glued at its end is reported instead of being matched by position
        /// </summary>
        [TestMethod]
        public void UngluedConnectorIsReported()
        {
            List<string> problems = ImportChangedDrawing("39", "EndX", false);

            Assert.HasCount(1, problems);
            Assert.AreEqual("The connector (shape 39) is not glued at its end.", problems[0]);
        }

        /// <summary>
        /// A connector between states without a name is reported, because only the branches leaving a fork node are unnamed
        /// </summary>
        [TestMethod]
        public void UnnamedTransitionIsReported()
        {
            List<string> problems = ImportChangedDrawing("31", null, true);

            Assert.HasCount(1, problems);
            Assert.AreEqual("The connector (shape 31) has no transition name; only the branches leaving a fork node are unnamed.", problems[0]);
        }
        #endregion

        #region Methods
        /// <summary>
        /// Imports a copy of the Account drawing changed in memory and returns the problems the importer reports
        /// </summary>
        /// <param name="shapeId">Visio id of the shape to change</param>
        /// <param name="connectCellToRemove">BeginX or EndX to unglue that end of the connector, or null</param>
        /// <param name="removeText">True to remove the text of the shape</param>
        /// <returns>Problems reported</returns>
        static List<string> ImportChangedDrawing(string shapeId, string? connectCellToRemove, bool removeText)
        {
            MemoryStream drawing = new MemoryStream();
            using (FileStream file = File.OpenRead(GetDrawingPath(AccountCodeGenerationTests.FindSolutionFolder())))
            {
                file.CopyTo(drawing);
            }

            using (ZipArchive archive = new ZipArchive(drawing, ZipArchiveMode.Update, true))
            {
                ZipArchiveEntry? pageEntry = archive.GetEntry("visio/pages/page1.xml");
                Assert.IsNotNull(pageEntry, "The drawing no longer has the page the test changes.");
                XDocument page;
                using (Stream pageStream = pageEntry.Open())
                {
                    page = XDocument.Load(pageStream);
                }

                List<XElement> elementsToRemove = new List<XElement>();
                foreach (XElement connect in page.Descendants(VisioNamespace + "Connect"))
                {
                    if ((string?)connect.Attribute("FromSheet") == shapeId && (string?)connect.Attribute("FromCell") == connectCellToRemove)
                    {
                        elementsToRemove.Add(connect);
                    }
                }

                foreach (XElement shape in page.Descendants(VisioNamespace + "Shape"))
                {
                    XElement? text = shape.Element(VisioNamespace + "Text");
                    if (removeText && (string?)shape.Attribute("ID") == shapeId && text != null)
                    {
                        elementsToRemove.Add(text);
                    }
                }

                Assert.IsNotEmpty(elementsToRemove, "The drawing no longer has the shape the test changes.");
                for (int i = 0; i < elementsToRemove.Count; i++)
                {
                    elementsToRemove[i].Remove();
                }

                pageEntry.Delete();
                ZipArchiveEntry changedEntry = archive.CreateEntry("visio/pages/page1.xml");
                using (Stream changedStream = changedEntry.Open())
                {
                    page.Save(changedStream);
                }
            }

            drawing.Position = 0;
            try
            {
                new VisioDiagramImporter().Import(drawing, "BPUA", "AccountUseCase.vsdx");
            }
            catch (VisioDiagramImportException exception)
            {
                return exception.Problems;
            }

            Assert.Fail("The changed drawing was imported without problems.");
            return new List<string>();
        }

        /// <summary>
        /// Gets the path of the Account drawing
        /// </summary>
        /// <param name="solutionFolder">Solution folder</param>
        /// <returns>Drawing path</returns>
        static string GetDrawingPath(string solutionFolder)
        {
            return Path.Combine(solutionFolder, "UseCaseDiagrams", "Account", "AccountUseCase.vsdx");
        }

        /// <summary>
        /// Finds a state of a diagram by its name
        /// </summary>
        /// <param name="diagram">Diagram</param>
        /// <param name="name">State name</param>
        /// <returns>State</returns>
        static BpuaDiagramState FindState(BpuaDiagram diagram, string name)
        {
            for (int i = 0; i < diagram.States.Count; i++)
            {
                if (diagram.States[i].Name == name)
                {
                    return diagram.States[i];
                }
            }

            throw new AssertFailedException("The diagram has no state " + name + ".");
        }

        /// <summary>
        /// Finds a transition of a diagram by its name
        /// </summary>
        /// <param name="diagram">Diagram</param>
        /// <param name="name">Transition name</param>
        /// <returns>Transition</returns>
        static BpuaDiagramTransition FindTransition(BpuaDiagram diagram, string name)
        {
            for (int i = 0; i < diagram.Transitions.Count; i++)
            {
                if (diagram.Transitions[i].Name == name)
                {
                    return diagram.Transitions[i];
                }
            }

            throw new AssertFailedException("The diagram has no transition " + name + ".");
        }
        #endregion
    }
}
