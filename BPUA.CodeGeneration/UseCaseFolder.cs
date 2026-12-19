using System;
using System.IO;
using System.Xml.Linq;

namespace BPUA.CodeGeneration
{
    /// <summary>
    /// The folder of one use case, for example UseCases\Account. It holds everything the use case consists of: the drawings in
    /// Diagrams, where the state diagram is &lt;UseCase&gt;UseCase.vsdx; the diagram imported from it in Generated\&lt;UseCase&gt;.json;
    /// the Directory.Build.props that states the domain, use case and deployment folder once for all projects; and the projects.
    /// </summary>
    public sealed class UseCaseFolder
    {
        #region Constants
        /// <summary>
        /// Name of the file MSBuild imports into every project below the use case folder
        /// </summary>
        public const string PropertiesFileName = "Directory.Build.props";

        /// <summary>
        /// Name of the build settings file in the solution folder, which identifies the solution folder
        /// </summary>
        public const string SharedBuildSettingsFileName = "SharedBuildSettings.props";

        /// <summary>
        /// Name of the subfolder that holds the drawings of the use case, edited in Visio
        /// </summary>
        public const string DiagramsFolderName = "Diagrams";
        #endregion

        #region Constructors
        /// <summary>
        /// Creates a use case folder
        /// </summary>
        /// <param name="path">Path of the use case folder</param>
        public UseCaseFolder(string path)
        {
            FullPath = Path.GetFullPath(path);
            SolutionFolder = FindSolutionFolder(FullPath);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the full path of the use case folder
        /// </summary>
        public string FullPath
        {
            get;
        }

        /// <summary>
        /// Gets the solution folder, which holds the shared build settings and the framework projects
        /// </summary>
        public string SolutionFolder
        {
            get;
        }

        /// <summary>
        /// Gets the path of the solution folder relative to the use case folder, for example ..\..
        /// </summary>
        public string SolutionFolderRelativePath
        {
            get
            {
                return Path.GetRelativePath(FullPath, SolutionFolder);
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Gets the path of the state diagram drawing: the one file named &lt;UseCase&gt;UseCase.vsdx in the Diagrams folder
        /// </summary>
        /// <returns>Drawing path</returns>
        public string GetDrawingPath()
        {
            string diagramsFolder = Path.Combine(FullPath, DiagramsFolderName);
            string[] drawingPaths = new string[0];
            if (Directory.Exists(diagramsFolder))
            {
                drawingPaths = Directory.GetFiles(diagramsFolder, "*UseCase.vsdx", SearchOption.TopDirectoryOnly);
            }

            if (drawingPaths.Length != 1)
            {
                throw new InvalidOperationException("The Diagrams folder of the use case must hold exactly one state diagram drawing named <UseCase>UseCase.vsdx; it holds " + drawingPaths.Length + ": " + diagramsFolder);
            }

            return drawingPaths[0];
        }

        /// <summary>
        /// Gets the path of the diagram imported from the drawing
        /// </summary>
        /// <param name="useCaseName">Use case name</param>
        /// <returns>Diagram path, for example UseCases\Account\Generated\Account.json</returns>
        public string GetDiagramPath(string useCaseName)
        {
            return Path.Combine(FullPath, UseCaseCodeGenerator.GeneratedFolderName, useCaseName + ".json");
        }

        /// <summary>
        /// Finds the diagram imported from the drawing: the one JSON file in the Generated folder
        /// </summary>
        /// <returns>Diagram path</returns>
        public string FindDiagramPath()
        {
            string generatedFolder = Path.Combine(FullPath, UseCaseCodeGenerator.GeneratedFolderName);
            string[] diagramPaths = new string[0];
            if (Directory.Exists(generatedFolder))
            {
                diagramPaths = Directory.GetFiles(generatedFolder, "*.json", SearchOption.TopDirectoryOnly);
            }

            if (diagramPaths.Length != 1)
            {
                throw new InvalidOperationException("The Generated folder of the use case must hold exactly one diagram; import the drawing first: " + generatedFolder);
            }

            return diagramPaths[0];
        }

        /// <summary>
        /// Reads a property of the use case from its Directory.Build.props
        /// </summary>
        /// <param name="propertyName">Property name, for example DomainName</param>
        /// <returns>Property value, or an empty string when the file or the property does not exist</returns>
        public string ReadProperty(string propertyName)
        {
            string propertiesPath = Path.Combine(FullPath, PropertiesFileName);
            if (!File.Exists(propertiesPath))
            {
                return string.Empty;
            }

            XDocument properties = XDocument.Load(propertiesPath);
            foreach (XElement element in properties.Descendants())
            {
                if (element.Name.LocalName == propertyName && element.Parent != null && element.Parent.Name.LocalName == "PropertyGroup")
                {
                    return element.Value.Trim();
                }
            }

            return string.Empty;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Finds the solution folder by walking up from the use case folder to the folder that holds the shared build settings
        /// </summary>
        /// <param name="useCaseFolder">Full path of the use case folder</param>
        /// <returns>Solution folder</returns>
        static string FindSolutionFolder(string useCaseFolder)
        {
            DirectoryInfo? folder = new DirectoryInfo(useCaseFolder).Parent;
            while (folder != null)
            {
                if (File.Exists(Path.Combine(folder.FullName, SharedBuildSettingsFileName)))
                {
                    return folder.FullName;
                }

                folder = folder.Parent;
            }

            throw new InvalidOperationException("No folder above the use case folder holds " + SharedBuildSettingsFileName + ": " + useCaseFolder);
        }
        #endregion
    }
}
