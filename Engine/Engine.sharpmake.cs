using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Sharpmake;

[module: Sharpmake.Include("Build/Module/Module.sharpmake.cs")]
[module: Sharpmake.Include("Source/Core/Core.sharpmake.cs")]
[module: Sharpmake.Include("Source/Launch/Launch.sharpmake.cs")]
[module: Sharpmake.Include("Source/Renderer/Renderer.sharpmake.cs")]
[module: Sharpmake.Include("ThirdParty/ThirdParty.sharpmake.cs")]

[Sharpmake.Generate]
public class EngineProject : ModuleProject
{
    public EngineProject()
    {
        Name = "Engine";
        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));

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
        AddModule<RendererModule>();
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "Engine";
        conf.ProjectFileName = "[project.Name]_[target.Platform]";
        conf.ProjectPath = @"[project.SharpmakeCsPath]\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\Binaries\[target.Platform]\[conf.Name]";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\Intermediate\Build\[project.Name]\[target.Platform]\[conf.Name]";

        // Nuget Dependencies
        conf.ReferencesByNuGetPackage.Add("Microsoft.Direct3D.D3D12", "1.621.0");

        // GLFW provides the native window and input layer.
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\ThirdParty\glfw\include");
        conf.AddPrivateDependency<GlfwProject>(target);
        conf.AddPrivateDependency<ChocProject>(target);
        conf.AddPrivateDependency<NFDExtendedProject>(target);
        conf.AddPrivateDependency<DirectX12Project>(target);
        conf.AddPrivateDependency<ShaderMakeProject>(target/*, DependencySetting.OnlyBuildOrder*/);
        conf.AddPrivateDependency<ImGuiProject>(target);

        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\Source");
        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\ThirdParty");

        // Platform defines for the multi-platform entry point (Launch.cpp).
        if (target.Platform == Platform.win64)
        {
            conf.Defines.Add("MORTAR_PLATFORM_WINDOWS");
            conf.Options.Add(Options.Vc.Linker.SubSystem.Windows);
        }
        else if (target.Platform == Platform.linux)
        {
            conf.Defines.Add("MORTAR_PLATFORM_LINUX");
        }

        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\Source\Public");
        //conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\Source\Private");

        conf.Options.Add(Options.Vc.General.PlatformToolset.v145);
        conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.Latest);
        
        BuildShaderPipeline(conf);
    }

    void BuildShaderPipeline(Configuration conf)
    {
        /* Compile the HLSL under Engine\Shaders before every build so the runtime
         * shader libraries can load the compiled blobs from next to the executable:
         *   Vulkan : "<TargetDir>\Shaders\SPIRV\<Name>_<Entry>.spirv"
         *   DX12   : "<TargetDir>\Shaders\DXIL\<Name>_<Entry>.dxil"
         */
        conf.EventPreBuildDescription = "Compiling shaders with ShaderMake (SPIR-V + DXIL)";
        /* The dxc argument selects the compiler; the .bat resolves it because each
         * backend needs a different DXC build:
         *   SPIRV -> "vulkan": a DXC with SPIR-V codegen (LunarG Vulkan SDK). If none
         *            is installed the pass is skipped with a warning, since only the
         *            DX12 backend loads DXIL blobs today.
         *   DXIL  -> "auto": the Windows SDK DXC, which ships the adjacent dxil.dll
         *            needed to sign DXIL. Never pass "$(VULKAN_SDK)\Bin\dxc.exe" here:
         *            when VULKAN_SDK is unset MSBuild expands it to "\Bin\dxc.exe".
         */
        conf.EventPreBuild.Add(@"call ""$(SolutionDir)Engine\Shaders\CompileProjectShaders.bat"" nopause ""$(TargetDir)Shaders"" ""[target.Name]"" ""$(SolutionDir)Engine\ThirdParty\ShaderMake\Binaries\win64_[target.Name]\ShaderMake.exe"" vulkan SPIRV");
        conf.EventPreBuild.Add(@"call ""$(SolutionDir)Engine\Shaders\CompileProjectShaders.bat"" nopause ""$(TargetDir)Shaders"" ""[target.Name]"" ""$(SolutionDir)Engine\ThirdParty\ShaderMake\Binaries\win64_[target.Name]\ShaderMake.exe"" auto DXIL");
    }
}