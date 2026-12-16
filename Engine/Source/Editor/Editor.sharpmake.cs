using System.Collections.Generic;
using Sharpmake;

// The editor path. Everything under Source\Editor is built by the Editor SKU (ToolMode) only, see
// EngineProject.ConfigureBuildMode. It uses Source\Runtime, and Source\Runtime never uses it.
public class EditorModule : Module
{
    public EditorModule()
    {
    }
}
