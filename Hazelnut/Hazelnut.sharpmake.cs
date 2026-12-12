using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Sharpmake;

[module: Sharpmake.Include("../Engine/Engine.sharpmake.cs")]

[Sharpmake.Generate]
public class HazelnutProject : ModuleProject
{
    public HazelnutProject()
        : base(typeof(EngineTarget))
    {
        Name = "Hazelnut";
        AddTargets(EngineTarget.EditorTargets);

        SourceRootPath = @"[project.SharpmakeCsPath]\src";

        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, EngineTarget target)
    {
        conf.SolutionFolder = "Editor";
        conf.ProjectFileName = "[project.Name]_[target.Platform]";
        conf.ProjectPath = @"[project.SharpmakeCsPath]\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\Binaries\[target.Platform]\[target.FolderName]";
        conf.IntermediatePath =
            @"[project.SharpmakeCsPath]\Intermediate\Build\[project.Name]\[target.Platform]\[target.FolderName]";

        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\src");

        conf.AddPrivateDependency<EngineProject>(target);

        conf.ReferencesByNuGetPackage.Add("Microsoft.Direct3D.D3D12", "1.621.0");

        conf.Options.Add(Options.Vc.Linker.SubSystem.Windows);
        conf.Options.Add(Options.Vc.General.PlatformToolset.v145);
        conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.Latest);
        conf.Options.Add(Options.Vc.Compiler.Exceptions.Enable);

        // Editor resources (Resources\Fonts, Resources\NewProjectTemplate, ...) are resolved
        // against the working directory, exactly like Hazelnut does in Hazel.
        conf.VcxprojUserFile = new Configuration.VcxprojUserFileSettings
        {
            LocalDebuggerWorkingDirectory = @"[project.SharpmakeCsPath]"
        };

        EngineProject.BuildShaderPipeline(conf);
    }
}
