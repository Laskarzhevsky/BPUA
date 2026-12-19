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
    /// Command line entry: BPUA.CodeGeneration &lt;diagram.json&gt; &lt;solution folder&gt; [--check], or
    /// BPUA.CodeGeneration import &lt;use case folder&gt; &lt;domain name&gt; [--check]
    /// </summary>
    /// <remarks>A use case folder, for example UseCaseDiagrams\Account, holds the drawings edited in Visio; the state diagram is the
    /// one drawing named &lt;UseCase&gt;UseCase.vsdx. The import writes the diagram to Generated\&lt;UseCase&gt;.json in that folder.</remarks>
    public static class Program
    {
        #region Public Methods
        /// <summary>
        /// Generates the use case code from a diagram, or imports a Visio drawing into a diagram; with --check only compares
        /// </summary>
        /// <param name="args">Diagram file, solution folder and the optional --check switch; or import, drawing, diagram file, domain name and the optional --check switch</param>
        /// <returns>0 when the files were written or match, 1 when the check found differences, 2 on wrong input</returns>
        public static int Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "import")
            {
                return Import(args);
            }

            if (args.Length < 2)
            {
                Console.Error.WriteLine("Usage: BPUA.CodeGeneration <diagram.json> <solution folder> [--check]");
                Console.Error.WriteLine("       BPUA.CodeGeneration import <use case folder> <domain name> [--check]");
                return 2;
            }

            string diagramPath = Path.GetFullPath(args[0]);
            string solutionFolder = Path.GetFullPath(args[1]);
            bool checkOnly = args.Length > 2 && args[2] == "--check";

            BpuaDiagramSerializer serializer = new BpuaDiagramSerializer();
            BpuaDiagram diagram = serializer.LoadFromFile(diagramPath);

            BpuaDiagramValidationResult validationResult = new BpuaDiagramValidator().Validate(diagram);
            for (int i = 0; i < validationResult.Messages.Count; i++)
            {
                BpuaDiagramValidationMessage message = validationResult.Messages[i];
                Console.WriteLine(message.Severity + " " + message.Code + " " + message.Message);
            }

            if (!validationResult.IsValid)
            {
                return 2;
            }

            List<GeneratedFile> files = new UseCaseCodeGenerator(diagram).Generate();
            GeneratedFilesWriter writer = new GeneratedFilesWriter(solutionFolder);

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
        #endregion

        #region Methods
        /// <summary>
        /// Imports the state diagram drawing of a use case folder into its Generated diagram file, or with --check only compares them
        /// </summary>
        /// <param name="args">import, use case folder, domain name and the optional --check switch</param>
        /// <returns>0 when the diagram file was written or matches, 1 when it differs, 2 on wrong input</returns>
        static int Import(string[] args)
        {
            if (args.Length < 3)
            {
                Console.Error.WriteLine("Usage: BPUA.CodeGeneration import <use case folder> <domain name> [--check]");
                return 2;
            }

            string useCaseFolder = Path.GetFullPath(args[1]);
            string domainName = args[2];
            bool checkOnly = args.Length > 3 && args[3] == "--check";

            if (!Directory.Exists(useCaseFolder))
            {
                Console.Error.WriteLine("The use case folder does not exist: " + useCaseFolder);
                return 2;
            }

            string[] drawingPaths = Directory.GetFiles(useCaseFolder, "*UseCase.vsdx", SearchOption.TopDirectoryOnly);
            if (drawingPaths.Length != 1)
            {
                Console.Error.WriteLine("The use case folder must hold exactly one state diagram drawing named <UseCase>UseCase.vsdx; it holds " + drawingPaths.Length + ": " + useCaseFolder);
                return 2;
            }

            string drawingPath = drawingPaths[0];
            BpuaDiagram diagram;
            try
            {
                diagram = new VisioDiagramImporter().Import(drawingPath, domainName);
            }
            catch (VisioDiagramImportException exception)
            {
                Console.Error.WriteLine(exception.Message);
                return 2;
            }

            BpuaDiagramValidationResult validationResult = new BpuaDiagramValidator().Validate(diagram);
            for (int i = 0; i < validationResult.Messages.Count; i++)
            {
                BpuaDiagramValidationMessage message = validationResult.Messages[i];
                Console.WriteLine(message.Severity + " " + message.Code + " " + message.Message);
            }

            if (!validationResult.IsValid)
            {
                return 2;
            }

            string generatedFolder = Path.Combine(useCaseFolder, UseCaseCodeGenerator.GeneratedFolderName);
            string diagramPath = Path.Combine(generatedFolder, diagram.Metadata.UseCaseName + ".json");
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
                Directory.CreateDirectory(generatedFolder);
                File.WriteAllBytes(diagramPath, expectedBytes);
                Console.WriteLine("Written: " + diagramPath);
            }

            return 0;
        }
        #endregion
    }
}
