using Sharpmake;

[module: Sharpmake.Include("../Engine/Engine.sharpmake.cs")]
[module: Sharpmake.Include("Interop/EditorInterop.sharpmake.cs")]

// The Avalonia editor (C#). It runs in one process with the engine: EditorInterop.dll holds the engine
// library, and Source\Native calls it through P/Invoke.
[Sharpmake.Generate]
public class EditorProject : CSharpProject
{
    public EditorProject()
    {
        Name = "Editor";
        RootPath = @"[project.SharpmakeCsPath]";
        SourceRootPath = @"[project.SharpmakeCsPath]\Source";

        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;
        ProjectSchema = CSharpProjectSchema.NetCore;
        ResourcesPath = string.Empty;

        PreImportProjects.Add(new ImportProject
        {
            Project = @"[project.SharpmakeCsPath]\Editor.Avalonia.props"
        });

        CustomProperties["PlatformTarget"] = "x64";
        // Keeps Editor.exe next to EditorInterop.dll instead of in a net10.0 folder below it.
        CustomProperties["AppendTargetFrameworkToOutputPath"] = "false";

        AddTargets(new Target(Platform.anycpu, DevEnv.vs2026, Optimization.Debug | Optimization.Release)
        {
            Framework = DotNetFramework.net10_0
        });
    }

    // The target of the C# project that goes with an editor build of the engine.
    public static Target GetManagedTarget(EngineTarget target)
    {
        return new Target(Platform.anycpu, target.DevEnv, target.Optimization)
        {
            Framework = DotNetFramework.net10_0
        };
    }

    [Configure]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "Editor";
        conf.ProjectFileName = "[project.Name]";
        conf.ProjectPath = @"[project.SharpmakeCsPath]\Intermediate\ProjectFiles";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\Intermediate\Build\[project.Name]\[target.Optimization]";
        conf.TargetPath = @"[project.SharpmakeCsPath]\Binaries\win64\[target.Optimization]";
        conf.Output = Configuration.OutputType.DotNetConsoleApp;

        // The P/Invoke source generator writes unsafe code.
        conf.Options.Add(Options.CSharp.AllowUnsafeBlocks.Enabled);

        conf.AddPrivateDependency<EditorInteropProject>(
            new EngineTarget(Platform.win64, target.DevEnv, target.Optimization, BuildType.Editor),
            DependencySetting.OnlyBuildOrder);

        conf.ReferencesByNuGetPackage.Add("Avalonia", "12.1.3");
        conf.ReferencesByNuGetPackage.Add("Avalonia.Desktop", "12.1.3");
        conf.ReferencesByNuGetPackage.Add("Avalonia.Themes.Fluent", "12.1.3");
        conf.ReferencesByNuGetPackage.Add("Avalonia.Fonts.Inter", "12.1.3");

        conf.ReferencesByNuGetPackage.Add("Dock.Avalonia", "12.1.0.7");
        conf.ReferencesByNuGetPackage.Add("Dock.Model.Mvvm", "12.1.0.7");
        conf.ReferencesByNuGetPackage.Add("Dock.Avalonia.Themes.Fluent", "12.1.0.7");

        conf.ReferencesByNuGetPackage.Add("ReactiveUI.Avalonia", "12.1.6");
    }
}
