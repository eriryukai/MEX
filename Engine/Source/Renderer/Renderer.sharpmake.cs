using System.Collections.Generic;
using Sharpmake;

public class RendererModule : Module
{
    public RendererModule()
    {
        AddDependency<CoreModule>();
    }
}
