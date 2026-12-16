using Sharpmake;

// Needs the Sharpmake platform extension of Sony's SDK (under NDA), see docs\Platforms.md in Sharpmake.
public class PS5 : IEnginePlatform
{
    public string Name
    {
        get { return "PS5"; }
    }

    // The extension chooses its Platform value, so the platform is found by the name it registers under.
    public Platform? FindSharpmakePlatform()
    {
        return EnginePlatformRegistry.FindRegistered("Prospero", "PS5");
    }
}
