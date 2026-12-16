using Sharpmake;

// Needs the Sharpmake platform extension of the Microsoft GDK (under NDA), see docs\Platforms.md in Sharpmake.
public class XboxSeries : IEnginePlatform
{
    public string Name
    {
        get { return "XboxSeries"; }
    }

    public string Define
    {
        get { return "MORTAR_PLATFORM_XBOX_SERIES"; }
    }

    public Platform? FindSharpmakePlatform()
    {
        return EnginePlatformRegistry.FindRegistered("Scarlett", "XboxSeries");
    }
}
