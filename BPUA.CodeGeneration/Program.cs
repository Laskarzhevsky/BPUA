using BPUA.CodeGeneration.Import;
using BPUA.CodeGeneration.Model;
using BPUA.CodeGeneration.Serialization;
using BPUA.CodeGeneration.Validation;

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace BPUA.CodeGeneration
{
    /// <summary>
    /// Command line entry: BPUA.CodeGeneration import &lt;use case folder&gt; [--domain &lt;name&gt;] [--check], or
    /// BPUA.CodeGeneration generate &lt;use case folder&gt; [--check]
    /// </summary>
    /// <remarks>A use case folder, for example UseCases\Account, holds everything of one use case: the drawings edited in Visio in its Diagrams
    /// folder, where the state diagram is the one drawing named &lt;UseCase&gt;UseCase.vsdx; the diagram imported from it in Generated\&lt;UseCase&gt;.json;
    /// the Directory.Build.props that states the domain, the use case and the deployment folder once; and the projects of the use case.
    /// The import reads the domain from Directory.Build.props; --domain is needed only for a new use case, before the generator has
    /// created that file.</remarks>
    public static class Program
    {
        #region Constants
        /// <summary>
        /// Usage text
        /// </summary>
        const string Usage = "Usage: BPUA.CodeGeneration import <use case folder> [--domain <name>] [--check]" + "\n" +
            "       BPUA.CodeGeneration generate <use case folder> [--check]";
        #endregion

        #region Public Methods
        /// <summary>
        /// Imports the Visio drawing of a use case into its diagram, or generates the use case code from the diagram; with --check
        /// only compares
        /// </summary>
        /// <param name="args">Command, use case folder and options</param>
        /// <returns>0 when the files were written or match, 1 when the check found differences, 2 on wrong input</returns>
        public static int Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.Error.WriteLine(Usage);
                return 2;
            }

            bool checkOnly = false;
            string domainName = string.Empty;
            for (int i = 2; i < args.Length; i++)
            {
                if (args[i] == "--check")
                {
                    checkOnly = true;
                }
                else if (args[i] == "--domain" && i + 1 < args.Length)
                {
                    domainName = args[i + 1];
                    i = i + 1;
                }
                else
                {
                    Console.Error.WriteLine("Unknown option: " + args[i]);
                    Console.Error.WriteLine(Usage);
                    return 2;
                }
            }

            if (!Directory.Exists(args[1]))
            {
                Console.Error.WriteLine("The use case folder does not exist: " + args[1]);
                return 2;
            }

            try
            {
                UseCaseFolder useCaseFolder = new UseCaseFolder(args[1]);
                if (args[0] == "import")
                {
                    return Import(useCaseFolder, domainName, checkOnly);
                }

                if (args[0] == "generate")
                {
                    return Generate(useCaseFolder, checkOnly);
                }
            }
            catch (InvalidOperationException exception)
            {
                Console.Error.WriteLine(exception.Message);
                return 2;
            }

            Console.Error.WriteLine(Usage);
            return 2;
        }
        #endregion

        #region Methods
        /// <summary>
        /// Generates the code of a use case from its diagram, or with --check only compares
        /// </summary>
        /// <param name="useCaseFolder">Use case folder</param>
        /// <param name="checkOnly">True to only compare</param>
        /// <returns>0 when the files were written or match, 1 when the check found differences, 2 on wrong input</returns>
        static int Generate(UseCaseFolder useCaseFolder, bool checkOnly)
        {
            BpuaDiagram diagram = new BpuaDiagramSerializer().LoadFromFile(useCaseFolder.FindDiagramPath());
            if (!WriteValidationMessages(diagram))
            {
                return 2;
            }

            List<GeneratedFile> files = new UseCaseCodeGenerator(diagram, useCaseFolder.SolutionFolderRelativePath).Generate();
            GeneratedFilesWriter writer = new GeneratedFilesWriter(useCaseFolder.FullPath);

            if (checkOnly)
            {
                List<string> problems = writer.Check(files);
                for (int i = 0; i < problems.Count; i++)
                {
                    Console.WriteLine(problems[i]);
                }

                Console.WriteLine($"Checked {files.Count} files: {problems.Count} problems.");
                if (problems.Count > 0)
                {
                    return 1;
                }

                return 0;
            }

            List<string> writtenPaths = writer.Write(files);
            for (int i = 0; i < writtenPaths.Count; i++)
            {
                Console.WriteLine("Written: " + writtenPaths[i]);
            }

            List<string> deletedPaths = writer.DeleteOrphanedFiles(files);
            for (int i = 0; i < deletedPaths.Count; i++)
            {
                Console.WriteLine("Deleted: " + deletedPaths[i]);
            }

            Console.WriteLine($"Generated {files.Count} files: {writtenPaths.Count} written, {deletedPaths.Count} deleted.");
            return 0;
        }

        /// <summary>
        /// Imports the state diagram drawing of a use case folder into its diagram file, or with --check only compares them
        /// </summary>
        /// <param name="useCaseFolder">Use case folder</param>
        /// <param name="domainName">Domain name given on the command line, or an empty string</param>
        /// <param name="checkOnly">True to only compare</param>
        /// <returns>0 when the diagram file was written or matches, 1 when it differs, 2 on wrong input</returns>
        static int Import(UseCaseFolder useCaseFolder, string domainName, bool checkOnly)
        {
            string propertiesDomainName = useCaseFolder.ReadProperty("DomainName");
            if (propertiesDomainName.Length > 0)
            {
                if (domainName.Length > 0 && domainName != propertiesDomainName)
                {
                    Console.Error.WriteLine("The domain " + domainName + " differs from the domain " + propertiesDomainName + " in " + UseCaseFolder.PropertiesFileName + ".");
                    return 2;
                }

                domainName = propertiesDomainName;
            }
            else if (domainName.Length == 0)
            {
                Console.Error.WriteLine("The use case folder has no " + UseCaseFolder.PropertiesFileName + " with a DomainName yet; give the domain with --domain.");
                return 2;
            }

            BpuaDiagram diagram;
            try
            {
                diagram = new VisioDiagramImporter().Import(useCaseFolder.GetDrawingPath(), domainName);
            }
            catch (VisioDiagramImportException exception)
            {
                Console.Error.WriteLine(exception.Message);
                return 2;
            }

            string propertiesUseCaseName = useCaseFolder.ReadProperty("UseCaseName");
            if (propertiesUseCaseName.Length > 0 && propertiesUseCaseName != diagram.Metadata.UseCaseName)
            {
                Console.Error.WriteLine("The drawing names the use case " + diagram.Metadata.UseCaseName + ", but " + UseCaseFolder.PropertiesFileName + " names it " + propertiesUseCaseName + ".");
                return 2;
            }

            if (!WriteValidationMessages(diagram))
            {
                return 2;
            }

            string diagramPath = useCaseFolder.GetDiagramPath(diagram.Metadata.UseCaseName);
            byte[] expectedBytes = Encoding.UTF8.GetBytes(DiagramFileText.Create(diagram));
            bool matches = File.Exists(diagramPath) && File.ReadAllBytes(diagramPath).AsSpan().SequenceEqual(expectedBytes);

            if (checkOnly)
            {
                if (matches)
                {
                    Console.WriteLine("The diagram matches the drawing.");
                    return 0;
                }

                Console.WriteLine("The diagram differs from the drawing: " + diagramPath);
                return 1;
            }

            if (matches)
            {
                Console.WriteLine("The diagram already matches the drawing.");
            }
            else
            {
                Directory.CreateDirectory(Path.Combine(useCaseFolder.FullPath, UseCaseCodeGenerator.GeneratedFolderName));
                File.WriteAllBytes(diagramPath, expectedBytes);
                Console.WriteLine("Written: " + diagramPath);
            }

            return 0;
        }

        /// <summary>
        /// Validates a diagram and writes the validation messages
        /// </summary>
        /// <param name="diagram">Diagram</param>
        /// <returns>True when the diagram is valid</returns>
        static bool WriteValidationMessages(BpuaDiagram diagram)
        {
            BpuaDiagramValidationResult validationResult = new BpuaDiagramValidator().Validate(diagram);
            for (int i = 0; i < validationResult.Messages.Count; i++)
            {
                BpuaDiagramValidationMessage message = validationResult.Messages[i];
                Console.WriteLine(message.Severity + " " + message.Code + " " + message.Message);
            }

            return validationResult.IsValid;
        }
        #endregion
    }
}
