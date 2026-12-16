using System;
using System.Linq;
using Sharpmake;

// Each platform is a folder of Platform, with the settings that go with it. IEnginePlatform and EnginePlatformRegistry are what they share.
[module: Sharpmake.Include("Platform/IEnginePlatform.sharpmake.cs")]
[module: Sharpmake.Include("Platform/EnginePlatformRegistry.sharpmake.cs")]
[module: Sharpmake.Include("Platform/*/*.sharpmake.cs")]

// The SKU: what a build is for. One configuration per SKU, so it is chosen when the project files are generated
// and reaches the C++ as MORTAR_WITH_EDITOR (see Engine.sharpmake.cs and Source\Runtime\Core\Build\BuildMode.h).
// Source\Runtime is built by both SKUs, Source\Editor by the Editor SKU only.
//   Game   : EngineMode. The game, without the editor code.
//   Editor : ToolMode. The editor code is compiled in. It is a SKU of the same engine, not a different engine.
// How a SKU is packaged is a separate decision, see EngineProject.ConfigureOutput.
[Fragment, Flags]
public enum BuildType
{
    Game = 1 << 0,
    Editor = 1 << 1,
}

public class EngineTarget : Target
{
    public BuildType BuildType;

    public EngineTarget() { }

    public EngineTarget(Platform platform, DevEnv devEnv, Optimization optimization, BuildType buildType)
        : base(platform, devEnv, optimization)
    {
        BuildType = buildType;
    }

    // The configuration name of the project, as shown in Visual Studio.     
    public override string Name
    {
        get
        {
            IEnginePlatform platform = EnginePlatformRegistry.Find(Platform);
            string platformName = platform == null ? null : platform.SolutionPlatformName;
            return platformName == null ? BaseName : BaseName + " " + platformName;
        }
    }

    // The configuration name without the platform, as shown in the solution ("Debug", "Debug Editor"),
    // where the platform is the platform column.
    public string BaseName
    {
        get { return BuildType == BuildType.Editor ? Optimization + " Editor" : Optimization.ToString(); }
    }

    // The same name without the space, for output and intermediate folders.
    public string FolderName
    {
        get { return BuildType == BuildType.Editor ? Optimization + "Editor" : Optimization.ToString(); }
    }

    // The platform this target is for, defined in Build\Target\Platform\<Name>.
    public IEnginePlatform EnginePlatform
    {
        get { return EnginePlatformRegistry.Get(Platform); }
    }

    // The target of a third party project that goes with this one.
    public Target ToThirdPartyTarget()
    {
        return new Target(Platform, DevEnv, Optimization);
    }

    // Runtime builds: the engine executable, on every platform to generate.
    public static EngineTarget[] GameTargets
    {
        get { return CreateTargets(BuildType.Game, platform => platform.GameOptimizations); }
    }

    // Editor builds, on the platforms that have an editor.
    public static EngineTarget[] EditorTargets
    {
        get { return CreateTargets(BuildType.Editor, platform => platform.EditorOptimizations); }
    }

    public static EngineTarget[] AllTargets
    {
        get { return GameTargets.Concat(EditorTargets).ToArray(); }
    }

    // One target per platform to generate (see EnginePlatformRegistry.Selected), skipping the ones with no
    // optimization for this build type.
    private static EngineTarget[] CreateTargets(BuildType buildType, Func<IEnginePlatform, Optimization> optimizations)
    {
        return EnginePlatformRegistry.Selected
            .Where(platform => optimizations(platform) != 0)
            .Select(platform => new EngineTarget(platform.SharpmakePlatform, platform.DevEnv, optimizations(platform), buildType))
            .ToArray();
    }
}
