using Sharpmake;

// Needs the Sharpmake platform extension of Nintendo's SDK (under NDA), see docs\Platforms.md in Sharpmake.
// Sharpmake already has the Platform value (nx): it is available once the extension registers it.
public class Switch : IEnginePlatform
{
    public string Name
    {
        get { return "Switch"; }
    }

    public Platform? FindSharpmakePlatform()
    {
        return EnginePlatformRegistry.FindBuiltIn(Platform.nx);
    }
}
