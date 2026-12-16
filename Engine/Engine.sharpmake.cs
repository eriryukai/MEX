using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Sharpmake;

[module: Sharpmake.Include("Build/Module/Module.sharpmake.cs")]
[module: Sharpmake.Include("Build/Target/EngineTarget.sharpmake.cs")]
// Runtime is built by both SKUs. Editor is built by the Editor SKU only (ToolMode), see ConfigureBuildMode.
[module: Sharpmake.Include("Source/Runtime/Core/Core.sharpmake.cs")]
[module: Sharpmake.Include("Source/Runtime/Launch/Launch.sharpmake.cs")]
[module: Sharpmake.Include("Source/Runtime/Project/Project.sharpmake.cs")]
[module: Sharpmake.Include("Source/Runtime/Renderer/Renderer.sharpmake.cs")]
[module: Sharpmake.Include("Source/Editor/Editor.sharpmake.cs")]
[module: Sharpmake.Include("ThirdParty/ThirdParty.sharpmake.cs")]

[Sharpmake.Generate]
public class EngineProject : ModuleProject
{
    public EngineProject()
        : base(typeof(EngineTarget))
    {
        Name = "Engine";
        AddTargets(EngineTarget.AllTargets);

        SourceRootPath = @"[project.SharpmakeCsPath]\Source";

        EnableCppModules = true;

        // "All Modules Are Public" from the VC++ Directories project page
        CustomProperties.Add("AllProjectBMIsArePublic", "false");
        // PublicModuleDirectories: "Public C++ Module Directories" from the VC++ Directories project page
        CustomProperties.Add("PublicModuleDirectories", @"$(ProjectDir)..\Public");

        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;

        AddModule<CoreModule>();
        AddModule<LaunchModule>();
        AddModule<ProjectModule>();
        AddModule<RendererModule>();
        AddModule<EditorModule>();

        AddShaderSources(Path.Combine(SharpmakeCsPath, "Shaders"));
    }

    // Lists the C# shader sources of Engine\Shaders in the project, the same way each module's
    // sharpmake script is listed next to its sources. A file outside SourceRootPath is filed under
    // the name of its folder, so they appear in a "Shaders" folder. The C++ build does not compile
    // them: BuildShaderPipeline does, through the C# project (Shaders.csproj) the Yotsuba compiler reads.
    void AddShaderSources(string shadersPath)
    {
        if (!Directory.Exists(shadersPath))
            return;

        foreach (string file in Directory.EnumerateFiles(shadersPath, "*.cs", SearchOption.AllDirectories))
        {
            // bin and obj hold what a C# build of Shaders.csproj generates, .cs files included.
            string relativePath = file.Substring(shadersPath.Length).TrimStart(Path.DirectorySeparatorChar);
            if (relativePath.StartsWith(@"bin\", StringComparison.OrdinalIgnoreCase) ||
                relativePath.StartsWith(@"obj\", StringComparison.OrdinalIgnoreCase))
                continue;

            NoneFiles.Add(file);
        }
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, EngineTarget target)
    {
        conf.SolutionFolder = "Engine";
        conf.ProjectFileName = "[project.Name]";
        conf.ProjectPath = @"[project.SharpmakeCsPath]\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\Binaries\[target.Platform]\[target.FolderName]";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\Intermediate\Build\[project.Name]\[target.Platform]\[target.FolderName]";

        ConfigureBuildMode(conf, target);
        ConfigureOutput(conf, target);

        // Third party libraries are built once per optimization, whatever the build type.
        Target thirdPartyTarget = target.ToThirdPartyTarget();

        // GLFW provides the native window and input layer.
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\ThirdParty\glfw\include");
        conf.AddPrivateDependency<GlfwProject>(thirdPartyTarget);
        conf.AddPrivateDependency<ChocProject>(thirdPartyTarget);
        conf.AddPrivateDependency<NFDExtendedProject>(thirdPartyTarget);
        conf.AddPublicDependency<ImGuiProject>(thirdPartyTarget);
        conf.AddPrivateDependency<YamlCppProject>(thirdPartyTarget);

        target.EnginePlatform.ConfigureEngine(conf, target);

        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\Source");
        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\ThirdParty");

        string configurationDefine = "MORTAR_CONFIGURATION_RETAIL";
        if (target.Optimization == Optimization.Debug)
            configurationDefine = "MORTAR_CONFIGURATION_DEBUG";
        else if (target.Optimization == Optimization.Release)
            configurationDefine = "MORTAR_CONFIGURATION_RELEASE";
        conf.Defines.Add(configurationDefine);
        conf.ExportDefines.Add(configurationDefine);

        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\Source\Public");
        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\Source\Private");

        conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.Latest);
        // yaml-cpp and std::filesystem report errors by throwing.
        conf.Options.Add(Options.Vc.Compiler.Exceptions.Enable);
    }

    // The SKU reaches the C++ here. The define is always there, 1 or 0, so that Core\Build\BuildMode.h can refuse a
    // build that lost it. ExportDefines gives it to the projects that link the engine (Hazelnut).
    void ConfigureBuildMode(Configuration conf, EngineTarget target)
    {
        bool toolMode = target.BuildType == BuildType.Editor;

        string withEditor = "MORTAR_WITH_EDITOR=" + (toolMode ? "1" : "0");
        conf.Defines.Add(withEditor);
        conf.ExportDefines.Add(withEditor);

        // The editor path: Source\Editor stays visible in the project, but only the ToolMode configurations build it.
        // Anchored on the folder itself, so that where the repository sits does not matter.
        if (!toolMode)
            conf.SourceFilesBuildExcludeRegex.Add(Regex.Escape(Path.Combine(SharpmakeCsPath, "Source", "Editor")) + @"[\\/]");
    }

    // How the SKU is packaged, which is not the SKU. The game is the executable. In ToolMode the engine is a
    // library that the editor executable (Hazelnut) links, so the editor runs in the same process. A different
    // editor host changes this, and not the SKU.
    void ConfigureOutput(Configuration conf, EngineTarget target)
    {
        if (target.BuildType == BuildType.Editor)
            conf.Output = Configuration.OutputType.Lib;
    }

    public static void BuildShaderPipeline(Configuration conf)
    {
        /* Compile every shader before each build of the executable, so the runtime shader
         * library can load the compiled blobs from next to it:
         *   "<TargetDir>\Shaders\DXIL\<Class>_<Entry>.dxil"
         *
         * Shaders are written in C# (Engine\Shaders\*.cs) and compiled by Yotsuba:
         *   C# -> HLSL (the Yotsuba compiler, through Shaders.csproj) -> DXIL (the Windows SDK DXC)
         * BuildShaders.bat locates both tools itself and stops at the first failure.
         *
         * Keep this a single command: EventPreBuild is a sorted set, so several entries would
         * run in alphabetical order, whatever the order they are added in.
         */
        conf.EventPreBuildDescription = "Compiling shaders (Yotsuba: C# to HLSL to DXIL)";
        conf.EventPreBuild.Add(@"call ""$(SolutionDir)Engine\Shaders\BuildShaders.bat"" nopause ""$(TargetDir)Shaders"" ""[target.Optimization]""");

        /* Visual Studio runs a pre-build step only when it decides to build the project, and
         * its fast up-to-date check does not look at the shader sources: after a shader-only
         * edit it would call the executable up to date and keep the stale blobs.
         * With the check off, every build of the executable runs BuildShaders.bat, which does
         * nothing when no shader changed. MSBuild still compiles and links incrementally.
         */
        conf.CustomProperties["DisableFastUpToDateCheck"] = "true";
    }
}