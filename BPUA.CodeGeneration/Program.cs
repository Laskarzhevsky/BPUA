using BPUA.DiagramModel.Model;
using BPUA.DiagramModel.Serialization;
using BPUA.DiagramModel.Validation;

using System;
using System.Collections.Generic;
using System.IO;

namespace BPUA.CodeGeneration
{
    /// <summary>
    /// Command line entry: BPUA.CodeGeneration &lt;diagram.json&gt; &lt;solution folder&gt; [--check]
    /// </summary>
    public static class Program
    {
        #region Public Methods
        /// <summary>
        /// Generates the use case code from a diagram, or with --check only compares the solution folder with it
        /// </summary>
        /// <param name="args">Diagram file, solution folder and the optional --check switch</param>
        /// <returns>0 when the code was written or matches, 1 when the check found differences, 2 on wrong input</returns>
        public static int Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.Error.WriteLine("Usage: BPUA.CodeGeneration <diagram.json> <solution folder> [--check]");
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

            Console.WriteLine($"Generated {files.Count} files: {writtenPaths.Count} written.");
            return 0;
        }
        #endregion
    }
}
