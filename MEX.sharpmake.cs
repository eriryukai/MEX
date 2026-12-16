using Sharpmake;

[module: Sharpmake.Include(@"Engine\Engine.sharpmake.cs")]
[module: Sharpmake.Include(@"Hazelnut\Hazelnut.sharpmake.cs")]

[Sharpmake.Generate]
public class MEXSolution : Sharpmake.Solution
{
    public MEXSolution()
        : base(typeof(EngineTarget))
    {
        Name = "MEX";
        Format = SolutionFormat.Slnx;
        AddTargets(EngineTarget.AllTargets);

        IsFileNameToLower = false;
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, EngineTarget target)
    {
        conf.SolutionFileName = "[solution.Name]";
        conf.SolutionPath = @"[solution.SharpmakeCsPath]";

        conf.Name = target.BaseName;

        string solutionPlatformName = target.EnginePlatform.SolutionPlatformName;
        if (solutionPlatformName != null)
            conf.PlatformName = solutionPlatformName + Util.GetArchitectureDisplaySuffix(target);

        conf.AddProject<EngineProject>(target);

        if (target.BuildType == BuildType.Editor)
        {
            conf.AddProject<HazelnutProject>(target);
            conf.SetStartupProject<HazelnutProject>();
        }
    }
}

// The command line of the generator. Sharpmake runs each /option(...) on the method that declares it,
// and what is between the parentheses is C# code, so names are quoted:
//   GenerateProjectFiles.bat "/platforms('Windows','Linux')"
// The class needs a namespace: Sharpmake compiles the call in that namespace.
namespace MEXBuild
{
    public class Arguments
    {
        [CommandLine.Option("platforms", @"Platforms to generate for, by name (the folders of Engine\Build\Target\Platform). Default: the ones the engine builds today. Ex: /platforms('Windows','Linux')")]
        public void CommandLinePlatforms(params string[] platforms)
        {
            EnginePlatformRegistry.Select(platforms);
        }
    }
}

public static class Main
{
    [Sharpmake.Main]
    public static void SharpmakeMain(Sharpmake.Arguments arguments)
    {
        // Before any target is made: the targets depend on the platforms chosen.
        CommandLine.ExecuteOnObject(new MEXBuild.Arguments());

        KitsRootPaths.SetUseKitsRootForDevEnv(DevEnv.vs2026, KitsRootEnum.KitsRoot10, Options.Vc.General.WindowsTargetPlatformVersion.Latest);
        arguments.Generate<MEXSolution>();
    }
}