using Sharpmake;

public class Windows : IEnginePlatform
{
    public string Name
    {
        get { return "Windows"; }
    }

    public bool EnabledByDefault
    {
        get { return true; }
    }

    public string SolutionPlatformName
    {
        get { return null; }
    }

    public Platform? FindSharpmakePlatform()
    {
        return EnginePlatformRegistry.FindBuiltIn(Platform.win64);
    }

    public Optimization EditorOptimizations
    {
        get { return Optimization.Debug | Optimization.Release; }
    }

    public void Configure(Project.Configuration conf, EngineTarget target)
    {
        conf.Options.Add(Options.Vc.General.PlatformToolset.v145);

        conf.ReferencesByNuGetPackage.Add("Microsoft.Direct3D.D3D12", "1.621.0");
        conf.AddPrivateDependency<DirectX12Project>(target.ToThirdPartyTarget());
    }

    public void ConfigureGame(Project.Configuration conf, EngineTarget target)
    {
        conf.Options.Add(Options.Vc.Linker.SubSystem.Windows);

        EngineProject.BuildShaderPipeline(conf);
    }
}