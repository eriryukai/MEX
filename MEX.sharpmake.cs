using Sharpmake;

[module: Sharpmake.Include(@"Engine\Engine.sharpmake.cs")]

[Sharpmake.Generate]
public class MEXSolution : Sharpmake.Solution
{
    public MEXSolution()
    {
        Name = "MEX";
        Format = SolutionFormat.Slnx;
        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));

        IsFileNameToLower = false;
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFileName = "[solution.Name]";
        conf.SolutionPath = @"[solution.SharpmakeCsPath]";
        conf.AddProject<EngineProject>(target);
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