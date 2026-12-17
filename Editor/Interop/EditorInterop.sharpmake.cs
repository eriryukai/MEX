using Sharpmake;

[module: Sharpmake.Include("../../Engine/Engine.sharpmake.cs")]

// The native half of the Avalonia editor: a DLL that links the engine library, the way Hazelnut does, and
// exports the C functions the C# editor calls.
[Sharpmake.Generate]
public class EditorInteropProject : ModuleProject
{
    public EditorInteropProject()
        : base(typeof(EngineTarget))
    {
        Name = "EditorInterop";
        AddTargets(EngineTarget.EditorTargets);

        SourceRootPath = @"[project.SharpmakeCsPath]\Source";

        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, EngineTarget target)
    {
        conf.SolutionFolder = "Editor";
        conf.ProjectFileName = "[project.Name]_[target.Platform]";
        conf.ProjectPath = @"[project.SharpmakeCsPath]\Intermediate\ProjectFiles";
        // Editor.exe loads this DLL from its own folder (see EditorProject).
        conf.TargetPath = @"[project.SharpmakeCsPath]\..\Binaries\[target.Platform]\[target.Optimization]";
        conf.IntermediatePath =
            @"[project.SharpmakeCsPath]\Intermediate\Build\[project.Name]\[target.Platform]\[target.FolderName]";

        conf.Output = Configuration.OutputType.Dll;

        conf.AddPrivateDependency<EngineProject>(target);

        conf.Options.Add(Options.Vc.General.PlatformToolset.v145);
        conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.Latest);
        // The engine's project code reports errors by throwing. The exports catch them.
        conf.Options.Add(Options.Vc.Compiler.Exceptions.Enable);
    }
}
