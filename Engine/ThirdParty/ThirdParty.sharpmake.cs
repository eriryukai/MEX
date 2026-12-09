using Sharpmake;

// Third-party libraries are built as standalone static libraries and linked
// into the engine through project dependencies.
[Sharpmake.Generate]
public class GlfwProject : Project
{
    public GlfwProject()
    {
        Name = "glfw";
        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));

        SourceRootPath = @"[project.SharpmakeCsPath]\glfw\src";

        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;

        // GLFW ships every platform backend in the same source folder. Only the
        // Win32 backend is built here, so keep the other platforms out of the
        // project (their sources would not compile on Windows).
        SourceFilesExclude.Add(
            "cocoa_init.m", "cocoa_joystick.m", "cocoa_monitor.m", "cocoa_window.m", "nsgl_context.m",
            "cocoa_time.c",
            "linux_joystick.c", "posix_module.c", "posix_poll.c", "posix_thread.c", "posix_time.c", "macos_time.c",
            "wl_init.c", "wl_monitor.c", "wl_window.c",
            "x11_init.c", "x11_monitor.c", "x11_window.c", "xkb_unicode.c", "glx_context.c"
        );
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.ProjectFileName = "[project.Name]_[target.Platform]";
        conf.ProjectPath = @"[project.SharpmakeCsPath]\..\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\..\Binaries\[target.Platform]\[conf.Name]";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\..\Intermediate\Build\[project.Name]\[target.Platform]\[conf.Name]";

        conf.Output = Configuration.OutputType.Lib;

        // Public headers for consumers, private headers for GLFW itself.
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\glfw\include");
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\glfw\src");

        // Win32 backend configuration, mirroring GLFW's CMake build.
        conf.Defines.Add("_GLFW_WIN32");
        conf.Defines.Add("UNICODE");
        conf.Defines.Add("_UNICODE");
        conf.Defines.Add("_CRT_SECURE_NO_WARNINGS");

        // Win32 window creation dependencies.
        conf.LibraryFiles.Add("gdi32.lib");
        conf.LibraryFiles.Add("user32.lib");
        conf.LibraryFiles.Add("shell32.lib");

        conf.Options.Add(Options.Vc.General.PlatformToolset.v145);
    }
}

[Export]
public class ChocProject : Project
{
    public ChocProject()
    {
        Name = "Choc";

        SourceFilesExtensions.Clear();
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;

        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));
    }

    [Configure]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]");
    }
}

[Generate]
public class NFDExtendedProject : Project
{
    public NFDExtendedProject()
    {
        Name = "NFD-Extended";
        SourceRootPath = @"[project.SharpmakeCsPath]\nativefiledialog-extended\src";
        SourceFilesExtensions.Clear();
        SourceFiles.AddRange(new[]
        {
            @"nfd_win.cpp",
            @"include\nfd.h", @"include\nfd.hpp"
        });
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;
        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));
    }

    [Configure]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.ProjectFileName = "[project.Name]";
        conf.ProjectPath = @"[project.SharpmakeCsPath]\nativefiledialog-extended\Intermediate\ProjectFiles";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\nativefiledialog-extended\Intermediate\[target.Platform]_[conf.Name]";
        conf.TargetPath = @"[project.SharpmakeCsPath]\nativefiledialog-extended\Binaries\[target.Platform]_[conf.Name]";
        conf.Output = Configuration.OutputType.Lib;

        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\nativefiledialog-extended\src\include");

        conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.Latest);
        conf.Options.Add(Options.Vc.Compiler.Exceptions.Enable);
        conf.Defines.Add("WIN32_LEAN_AND_MEAN");
        conf.Defines.Add("NOMINMAX");
    }
}

[Export]
public class DirectX12Project : Project
{
    public DirectX12Project()
    {
        Name = "DirectX12";

        SourceFilesExtensions.Clear();
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;

        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));
    }

    [Configure]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\..\..\packages\Microsoft.Direct3D.D3D12.1.621.0\build\native\include");

        conf.LibraryFiles.Add("d3d12.lib");
        conf.LibraryFiles.Add("dxgi.lib");
        conf.LibraryFiles.Add("dxguid.lib");
        conf.LibraryFiles.Add("d3dcompiler.lib");
    }
}

[Generate]
public class ImGuiProject : Project
{
    public ImGuiProject()
    {
        Name = "ImGui";
        SourceRootPath = @"[project.SharpmakeCsPath]\imgui";
        SourceFilesExtensions.Clear();
        SourceFiles.AddRange(new[]
        {
            @"imgui.cpp", @"imgui.h",
            @"imgui_demo.cpp",
            @"imgui_draw.cpp",
            @"imgui_tables.cpp",
            @"imgui_widgets.cpp",
            @"imconfig.h",
            @"imgui_internal.h",
            @"misc\cpp\imgui_stdlib.cpp", @"misc\cpp\imgui_stdlib.h",
            @"backends\imgui_impl_glfw.cpp", @"backends\imgui_impl_glfw.h",
            @"backends\imgui_impl_dx12.cpp", @"backends\imgui_impl_dx12.h"
        });
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;
        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));
    }

    [Configure]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.ProjectFileName = "[project.Name]";
        conf.ProjectPath = @"[project.SharpmakeCsPath]\imgui\Intermediate\ProjectFiles";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\imgui\Intermediate\[target.Platform]_[conf.Name]";
        conf.TargetPath = @"[project.SharpmakeCsPath]\imgui\Binaries\[target.Platform]_[conf.Name]";
        conf.Output = Configuration.OutputType.Lib;

        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\imgui");
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\imgui\backends");
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\imgui\misc\cpp");
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\glfw\include");

        conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.Latest);
        conf.Options.Add(Options.Vc.Compiler.Exceptions.Enable);
        conf.AdditionalCompilerOptions.Add("/utf-8");
        conf.Defines.Add("WIN32_LEAN_AND_MEAN");
        conf.Defines.Add("NOMINMAX");

        conf.AddPrivateDependency<DirectX12Project>(target);
    }
}

[Generate]
public class YamlCppProject : Project
{
    public YamlCppProject()
    {
        Name = "yaml-cpp";
        SourceRootPath = @"[project.SharpmakeCsPath]\yaml-cpp\src";
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;
        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));
    }

    [Configure]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.ProjectFileName = "[project.Name]_[target.Platform]";
        conf.ProjectPath = @"[project.SharpmakeCsPath]\..\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\..\Binaries\[target.Platform]\[conf.Name]";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\..\Intermediate\Build\[project.Name]\[target.Platform]\[conf.Name]";

        conf.Output = Configuration.OutputType.Lib;

        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\yaml-cpp\include");

        // yaml-cpp reports malformed documents and missing keys by throwing.
        conf.Options.Add(Options.Vc.Compiler.Exceptions.Enable);
        conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.CPP20);
        conf.Options.Add(Options.Vc.General.WarningLevel.Level3);
        conf.Options.Add(Options.Vc.General.PlatformToolset.v145);
        conf.Defines.Add("_CRT_SECURE_NO_WARNINGS");
    }
}

[Export]
public class GLMProject : Project
{
    public GLMProject()
    {
        Name = "glm";

        SourceFilesExtensions.Clear();
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;

        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\glm");
    }
}

[Export]
public class TinyObjLoaderProject : Project
{
    public TinyObjLoaderProject()
    {
        Name = "TinyObjLoader";

        SourceFilesExtensions.Clear();
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;

        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));
    }

    [Configure]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\tinyobjloader");
    }
}

[Export]
public class StbProject : Project
{
    public StbProject()
    {
        Name = "stb";

        SourceFilesExtensions.Clear();
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;

        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));
    }

    [Configure]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\stb");
    }
}
