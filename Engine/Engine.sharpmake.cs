using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Sharpmake;

[module: Sharpmake.Include("Build/Module/Module.sharpmake.cs")]
[module: Sharpmake.Include("Build/Target/EngineTarget.sharpmake.cs")]
[module: Sharpmake.Include("Source/Core/Core.sharpmake.cs")]
[module: Sharpmake.Include("Source/Launch/Launch.sharpmake.cs")]
[module: Sharpmake.Include("Source/Project/Project.sharpmake.cs")]
[module: Sharpmake.Include("Source/Renderer/Renderer.sharpmake.cs")]
[module: Sharpmake.Include("ThirdParty/ThirdParty.sharpmake.cs")]

[Sharpmake.Generate]
public class EngineProject : ModuleProject
{
    public EngineProject()
        : base(typeof(EngineTarget))
    {
        Name = "Engine";
        AddTargets(EngineTarget.GameTargets, EngineTarget.EditorTargets);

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
        conf.ProjectFileName = "[project.Name]_[target.Platform]";
        conf.ProjectPath = @"[project.SharpmakeCsPath]\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\Binaries\[target.Platform]\[target.FolderName]";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\Intermediate\Build\[project.Name]\[target.Platform]\[target.FolderName]";

        if (target.BuildType == BuildType.Editor)
        {
            conf.Output = Configuration.OutputType.Lib;

            conf.Defines.Add("MORTAR_WITH_EDITOR");
            conf.ExportDefines.Add("MORTAR_WITH_EDITOR");
        }
        else
        {
            if (target.Platform == Platform.win64)
                conf.Options.Add(Options.Vc.Linker.SubSystem.Windows);

            BuildShaderPipeline(conf);
        }

        // Nuget Dependencies
        conf.ReferencesByNuGetPackage.Add("Microsoft.Direct3D.D3D12", "1.621.0");

        // Third party libraries are built once per optimization, whatever the build type.
        Target thirdPartyTarget = target.ToThirdPartyTarget();

        // GLFW provides the native window and input layer.
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\ThirdParty\glfw\include");
        conf.AddPrivateDependency<GlfwProject>(thirdPartyTarget);
        conf.AddPrivateDependency<ChocProject>(thirdPartyTarget);
        conf.AddPrivateDependency<NFDExtendedProject>(thirdPartyTarget);
        conf.AddPrivateDependency<DirectX12Project>(thirdPartyTarget);
        conf.AddPublicDependency<ImGuiProject>(thirdPartyTarget);
        conf.AddPrivateDependency<YamlCppProject>(thirdPartyTarget);
        conf.AddPrivateDependency<TinyObjLoaderProject>(thirdPartyTarget);
        conf.AddPrivateDependency<GLMProject>(thirdPartyTarget);
        conf.AddPrivateDependency<StbProject>(thirdPartyTarget);

        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\Source");
        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\ThirdParty");

        // Platform defines for the multi-platform entry point (Launch.cpp).
        if (target.Platform == Platform.win64)
        {
            conf.Defines.Add("NOMINMAX");
            conf.Defines.Add("MORTAR_PLATFORM_WINDOWS");
            conf.ExportDefines.Add("MORTAR_PLATFORM_WINDOWS");
        }
        else if (target.Platform == Platform.linux)
        {
            conf.Defines.Add("MORTAR_PLATFORM_LINUX");
            conf.ExportDefines.Add("MORTAR_PLATFORM_LINUX");
        }

        string configurationDefine = "MORTAR_CONFIGURATION_RETAIL";
        if (target.Optimization == Optimization.Debug)
            configurationDefine = "MORTAR_CONFIGURATION_DEBUG";
        else if (target.Optimization == Optimization.Release)
            configurationDefine = "MORTAR_CONFIGURATION_RELEASE";
        conf.Defines.Add(configurationDefine);
        conf.ExportDefines.Add(configurationDefine);

        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\Source\Public");
        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\Source\Private");

        conf.Options.Add(Options.Vc.General.PlatformToolset.v145);
        conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.Latest);
        // yaml-cpp and std::filesystem report errors by throwing.
        conf.Options.Add(Options.Vc.Compiler.Exceptions.Enable);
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