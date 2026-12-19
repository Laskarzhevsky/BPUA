using System.Collections.Generic;
using System.Text;

namespace BPUA.CodeGeneration
{
    public sealed partial class UseCaseCodeGenerator
    {
        #region Project Files
        /// <summary>
        /// Generates the Directory.Build.props of the use case folder and the project files of the use case: the base contract, one
        /// contract and one implementation project per application layer, and the request route project. All of them are created
        /// once, because the developer completes them: the deployment folder in Directory.Build.props, and any further references
        /// in the project files
        /// </summary>
        void GenerateProjectFiles()
        {
            GenerateUseCaseProperties();

            List<string> frameworkReferences = new List<string>();
            frameworkReferences.Add(GetFrameworkProjectPath("BPUA.Framework.FA.Abstractions"));
            AddProjectFile(ContractsNamespace, "Contracts of " + _diagram.Metadata.UseCaseName + " use case based on " + _diagram.Metadata.DomainName, frameworkReferences);

            List<string> layers = GetLayers();
            List<string> routeReferences = new List<string>();
            for (int i = 0; i < layers.Count; i++)
            {
                string layerName = layers[i];
                string layerText = GetLayerText(layerName);
                string layerContractsProject = ContractsNamespace + "." + layerName;

                List<string> contractReferences = new List<string>();
                contractReferences.Add(GetUseCaseProjectPath(ContractsNamespace));
                AddProjectFile(layerContractsProject, "Contracts of the " + layerText + " layer of " + _diagram.Metadata.UseCaseName + " use case based on " + _diagram.Metadata.DomainName, contractReferences);

                List<string> layerReferences = new List<string>();
                layerReferences.Add(GetUseCaseProjectPath(layerContractsProject));
                layerReferences.Add(GetFrameworkProjectPath(GetFrameworkLayerProject(layerName)));
                AddProjectFile(RootNamespace + "." + layerName, char.ToUpperInvariant(layerText[0]) + layerText.Substring(1) + " components of " + _diagram.Metadata.UseCaseName + " use case based on " + _diagram.Metadata.DomainName, layerReferences);

                routeReferences.Add(GetUseCaseProjectPath(layerContractsProject));
            }

            routeReferences.Add(GetFrameworkProjectPath("BPUA.Framework.FA.Abstractions"));
            routeReferences.Add(GetFrameworkProjectPath("BPUA.Framework.FA.ProcessComponents"));
            routeReferences.Add(GetFrameworkProjectPath("BPUA.Framework.FA.Validation"));
            AddProjectFile(RootNamespace + ".RequestRouteHandlers", "Request route handlers of " + _diagram.Metadata.UseCaseName + " use case based on " + _diagram.Metadata.DomainName, routeReferences);
        }

        /// <summary>
        /// Generates the Directory.Build.props of the use case folder. MSBuild imports it into every project of the use case, so the
        /// shared build settings, the domain, the use case and the deployment folder are stated once instead of in every project
        /// </summary>
        void GenerateUseCaseProperties()
        {
            AddFile(UseCaseFolder.PropertiesFileName, $$"""
<Project>
  <Import Project="{{_solutionFolderRelativePath}}\{{UseCaseFolder.SharedBuildSettingsFileName}}" />

  <!-- The use case all projects in this folder belong to -->
  <PropertyGroup>
    <DomainName>{{_diagram.Metadata.DomainName}}</DomainName>
    <UseCaseName>{{_diagram.Metadata.UseCaseName}}</UseCaseName>

    <!-- The subfolder of the plugin folder the use case is deployed to, for example Libraries\Setup\Administration; when empty, the use case is deployed to PluginFolder\{{RootNamespace}} -->
    <PluginFolderSubdir></PluginFolderSubdir>
  </PropertyGroup>
</Project>
""", GeneratedFileOwnership.CreatedOnce, true);
        }

        /// <summary>
        /// Adds the project file of one use case project. The shared build settings and the use case properties come from the
        /// Directory.Build.props of the use case folder
        /// </summary>
        /// <param name="projectName">Project name, which is also its folder name, for example BPUA.Account.BL</param>
        /// <param name="description">Assembly description</param>
        /// <param name="referencedProjectPaths">Paths of the referenced project files, relative to the project folder</param>
        void AddProjectFile(string projectName, string description, List<string> referencedProjectPaths)
        {
            StringBuilder references = new StringBuilder();
            for (int i = 0; i < referencedProjectPaths.Count; i++)
            {
                references.Append("    <ProjectReference Include=\"" + referencedProjectPaths[i] + "\" />\n");
            }

            AddFile(projectName + "\\" + projectName + ".csproj", $$"""
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <AssemblyAttribute Include="System.Reflection.AssemblyDescriptionAttribute">
      <_Parameter1>{{description}}</_Parameter1>
    </AssemblyAttribute>
  </ItemGroup>

  <ItemGroup>
{{references}}  </ItemGroup>
</Project>
""", GeneratedFileOwnership.CreatedOnce, true);
        }

        /// <summary>
        /// Gets the path of a project of the use case relative to another project of the use case
        /// </summary>
        /// <param name="projectName">Project name, for example BPUA.Account.Contracts</param>
        /// <returns>Relative path, for example ..\BPUA.Account.Contracts\BPUA.Account.Contracts.csproj</returns>
        static string GetUseCaseProjectPath(string projectName)
        {
            return "..\\" + projectName + "\\" + projectName + ".csproj";
        }

        /// <summary>
        /// Gets the path of a framework project relative to a project of the use case
        /// </summary>
        /// <param name="projectName">Project name, for example BPUA.Framework.FA.Abstractions</param>
        /// <returns>Relative path, for example ..\..\..\BPUA.Framework.FA.Abstractions\BPUA.Framework.FA.Abstractions.csproj</returns>
        string GetFrameworkProjectPath(string projectName)
        {
            return "..\\" + _solutionFolderRelativePath + "\\" + projectName + "\\" + projectName + ".csproj";
        }

        /// <summary>
        /// Gets the framework project that the implementation of an application layer builds on
        /// </summary>
        /// <param name="layerName">Application layer name</param>
        /// <returns>Framework project name, for example BPUA.Framework.FA.BusinessLogic</returns>
        static string GetFrameworkLayerProject(string layerName)
        {
            if (layerName == "SL")
            {
                return "BPUA.Framework.FA.StateLogic";
            }
            else if (layerName == "BL")
            {
                return "BPUA.Framework.FA.BusinessLogic";
            }
            else if (layerName == "DPL")
            {
                return "BPUA.Framework.FA.DataProcessingLogic";
            }
            else
            {
                return "BPUA.Framework.FA.DataAccessLogic";
            }
        }
        #endregion
    }
}
