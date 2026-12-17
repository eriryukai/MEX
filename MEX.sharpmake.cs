using Sharpmake;

[module: Sharpmake.Include(@"Engine\Engine.sharpmake.cs")]
[module: Sharpmake.Include(@"Hazelnut\Hazelnut.sharpmake.cs")]
[module: Sharpmake.Include(@"Editor\Editor.sharpmake.cs")]

[Sharpmake.Generate]
public class MEXSolution : Sharpmake.Solution
{
    public MEXSolution()
        : base(typeof(EngineTarget))
    {
        Name = "MEX";
        Format = SolutionFormat.Slnx;
        AddTargets(EngineTarget.GameTargets, EngineTarget.EditorTargets);

        IsFileNameToLower = false;
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, EngineTarget target)
    {
        conf.SolutionFileName = "[solution.Name]";
        conf.SolutionPath = @"[solution.SharpmakeCsPath]";
        conf.AddProject<EngineProject>(target);

        if (target.BuildType == BuildType.Editor)
        {
            conf.AddProject<HazelnutProject>(target);
            conf.SetStartupProject<HazelnutProject>();

            conf.AddProject<EditorInteropProject>(target);
            conf.AddProject<EditorProject>(EditorProject.GetManagedTarget(target));
        }
    }
}

public static class Main
{
    [Sharpmake.Main]
    public static void SharpmakeMain(Sharpmake.Arguments arguments)
    {
        KitsRootPaths.SetUseKitsRootForDevEnv(DevEnv.vs2026, KitsRootEnum.KitsRoot10, Options.Vc.General.WindowsTargetPlatformVersion.Latest);
        arguments.Generate<MEXSolution>();
    }
}