using System.Linq;
using Sharpmake;

/* One platform the engine can be built for.
 *
 * A platform is a folder of Build\Target\Platform holding one class that implements IEnginePlatform
 * (Windows\Windows.sharpmake.cs, Linux\Linux.sharpmake.cs, ...). To add a platform, add its folder:
 * EngineTarget includes every Platform\*\*.sharpmake.cs and EnginePlatformRegistry finds the class by reflection.
 *
 * The folder name is also the name C++ sources use for their platform code: with Source\...\Platform\Windows\,
 * the files of that folder build for Windows only, and the ones of Platform\Linux\ for Linux only
 * (see ConfigureEngine).
 *
 * Name and FindSharpmakePlatform have no body, like a pure virtual function (= 0): every platform
 * implements them. The other members have a default. A platform replaces one by declaring a public
 * member with the same name and signature. Two things to know about default interface members:
 * a platform can not call the default from its own implementation, and a misspelled name is not an
 * error, the platform just keeps the default.
 */
public interface IEnginePlatform
{
    string Name { get; }

    // The platform in Sharpmake's terms, or null when this Sharpmake can not generate for it.
    // Sharpmake ships Windows and Linux. Consoles come from a platform extension, see EnginePlatformRegistry.FindRegistered.
    Platform? FindSharpmakePlatform();

    // False when Sharpmake has no support for the platform, for example a console whose extension is not loaded.
    bool IsAvailable
    {
        get { return FindSharpmakePlatform().HasValue; }
    }

    Platform SharpmakePlatform
    {
        get
        {
            Platform? platform = FindSharpmakePlatform();
            if (!platform.HasValue)
                throw new Error("Platform '{0}' is not available: Sharpmake has no platform support registered for it.", Name);
            return platform.Value;
        }
    }

    DevEnv DevEnv
    {
        get { return DevEnv.vs2026; }
    }

    // Generated when no platform is asked for.
    bool EnabledByDefault
    {
        get { return false; }
    }

    Optimization GameOptimizations
    {
        get { return Optimization.Debug | Optimization.Release | Optimization.Retail; }
    }

    // 0 for a platform without an editor.
    Optimization EditorOptimizations
    {
        get { return 0; }
    }

    // How the platform is called in Visual Studio. It is the platform column of the solution ("Debug|<name>"),
    // and the end of the project's configuration names ("Debug <name>|x64"). The platforms share one project,
    // and Visual Studio refuses two configurations of the same name and platform: Sharpmake's Linux platform
    // is x64 like Windows, so by default a platform uses its own name. null keeps what Sharpmake gives it
    // (x64 for Windows).
    string SolutionPlatformName
    {
        get { return Name; }
    }

    string Define
    {
        get { return "MORTAR_PLATFORM_" + Name.ToUpperInvariant(); }
    }

    // Configures the Engine project for this platform. Called for every configuration of the platform.
    void ConfigureEngine(Project.Configuration conf, EngineTarget target)
    {
        conf.Defines.Add(Define);
        conf.ExportDefines.Add(Define);

        // The code of every platform stays visible in the project, but only the one of this platform is built.
        foreach (IEnginePlatform other in EnginePlatformRegistry.All.Where(p => p != this))
            conf.SourceFilesBuildExcludeRegex.Add(@"[\\/]Platform[\\/]" + other.Name + @"[\\/]");

        Configure(conf, target);

        if (target.BuildType == BuildType.Editor)
            ConfigureEditor(conf, target);
        else
            ConfigureGame(conf, target);
    }

    // Settings of every build type: toolchain options, dependencies, libraries.
    void Configure(Project.Configuration conf, EngineTarget target)
    {
    }

    // Settings of the game executable.
    void ConfigureGame(Project.Configuration conf, EngineTarget target)
    {
    }

    // Settings of the editor build, where the engine is a library.
    void ConfigureEditor(Project.Configuration conf, EngineTarget target)
    {
    }
}
