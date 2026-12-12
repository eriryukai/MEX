using System;
using Sharpmake;

// What a build is for.
//   Game   : the engine is the executable (the runtime).
//   Editor : the engine is a static library, linked by the editor executable (Hazelnut).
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

    // The configuration name, as shown in Visual Studio.
    public override string Name
    {
        get { return BuildType == BuildType.Editor ? Optimization + " Editor" : Optimization.ToString(); }
    }

    // The same name without the space, for output and intermediate folders.
    public string FolderName
    {
        get { return BuildType == BuildType.Editor ? Optimization + "Editor" : Optimization.ToString(); }
    }

    // The target of a third party project that goes with this one.
    public Target ToThirdPartyTarget()
    {
        return new Target(Platform, DevEnv, Optimization);
    }

    // Runtime builds: the engine executable.
    public static EngineTarget GameTargets
    {
        get
        {
            return new EngineTarget(
                Platform.win64,
                DevEnv.vs2026,
                Optimization.Debug | Optimization.Release | Optimization.Retail,
                BuildType.Game);
        }
    }

    // Editor builds. There is no Retail editor: Retail is what ships to players.
    public static EngineTarget EditorTargets
    {
        get
        {
            return new EngineTarget(
                Platform.win64,
                DevEnv.vs2026,
                Optimization.Debug | Optimization.Release,
                BuildType.Editor);
        }
    }
}
