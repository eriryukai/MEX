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
