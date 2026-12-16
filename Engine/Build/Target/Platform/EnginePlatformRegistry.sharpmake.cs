using System;
using System.Collections.Generic;
using System.Linq;
using Sharpmake;

// Every platform the engine has a definition for, and which of them are generated.
public static class EnginePlatformRegistry
{
    private static readonly Lazy<List<IEnginePlatform>> s_all = new Lazy<List<IEnginePlatform>>(Discover);
    private static readonly object s_selectionLock = new object();
    private static List<IEnginePlatform> s_selected;

    // One per class implementing IEnginePlatform, whether or not Sharpmake can generate for it.
    public static IReadOnlyList<IEnginePlatform> All
    {
        get { return s_all.Value; }
    }

    // The platforms to generate: the ones chosen with Select, or else the EnabledByDefault ones.
    public static IReadOnlyList<IEnginePlatform> Selected
    {
        get
        {
            lock (s_selectionLock)
            {
                if (s_selected == null)
                    s_selected = Resolve(new string[0]);
                return s_selected;
            }
        }
    }

    // Chooses the platforms by name. It is an error to ask for one that is unknown or not available,
    // and to choose after the targets were made.
    public static void Select(params string[] names)
    {
        lock (s_selectionLock)
        {
            if (s_selected != null)
                throw new Error("The platforms to generate were already chosen: select them before any target is made.");
            s_selected = Resolve(names);
        }
    }

    // The definition of a Sharpmake platform, or null if the engine has none.
    public static IEnginePlatform Find(Platform platform)
    {
        return All.FirstOrDefault(p => p.FindSharpmakePlatform() == platform);
    }

    // The definition of a Sharpmake platform.
    public static IEnginePlatform Get(Platform platform)
    {
        IEnginePlatform enginePlatform = Find(platform);
        if (enginePlatform == null)
            throw new Error("The engine has no definition for platform '{0}': add a folder for it under Build\\Target\\Platform.", platform);
        return enginePlatform;
    }

    // The platform when Sharpmake has built-in support for it. Sharpmake.CommonPlatforms registers them.
    public static Platform? FindBuiltIn(Platform platform)
    {
        return PlatformRegistry.Has<IPlatformDescriptor>(platform) ? platform : (Platform?)null;
    }

    // The platform of a Sharpmake platform extension, found by the name the extension gives it
    // (IPlatformDescriptor.SimplePlatformString). Extensions for platforms under NDA are not part of
    // Sharpmake, and the Platform value they use is theirs to choose, so it is looked up and not hard-coded.
    public static Platform? FindRegistered(params string[] simpleNames)
    {
        foreach (Platform platform in PlatformRegistry.GetAvailablePlatforms<IPlatformDescriptor>())
        {
            string registeredName = PlatformRegistry.Get<IPlatformDescriptor>(platform).SimplePlatformString;
            if (simpleNames.Contains(registeredName, StringComparer.OrdinalIgnoreCase))
                return platform;
        }
        return null;
    }

    private static List<IEnginePlatform> Resolve(string[] names)
    {
        var selected = new List<IEnginePlatform>();

        if (names.Length == 0)
        {
            selected.AddRange(All.Where(p => p.EnabledByDefault && p.IsAvailable));
        }
        else
        {
            foreach (string name in names.Select(n => n.Trim()).Where(n => n.Length != 0))
            {
                IEnginePlatform platform = All.FirstOrDefault(p => string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase));
                if (platform == null)
                    throw new Error("Unknown platform '{0}'. The engine has: {1}.", name, string.Join(", ", All.Select(p => p.Name)));
                if (!platform.IsAvailable)
                    throw new Error(
                        "Platform '{0}' is not available: Sharpmake has no platform support registered for it. " +
                        "Platforms under NDA need the Sharpmake platform extension of their SDK, " +
                        "loaded with [module: Sharpmake.Reference(\"<extension>.dll\")].",
                        platform.Name);
                if (!selected.Contains(platform))
                    selected.Add(platform);
            }
        }

        if (selected.Count == 0)
            throw new Error("No platform to generate for.");

        return selected;
    }

    private static List<IEnginePlatform> Discover()
    {
        return typeof(IEnginePlatform).Assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(IEnginePlatform).IsAssignableFrom(t))
            .Select(t => (IEnginePlatform)Activator.CreateInstance(t))
            .OrderBy(p => p.Name, StringComparer.Ordinal)
            .ToList();
    }
}
