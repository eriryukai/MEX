# Setup
## Dependencies
- Install Visual Studio 2026 [Link](https://visualstudio.microsoft.com/)
- Install .NET 11 SDK [Link](https://dotnet.microsoft.com/en-us/download/dotnet/11.0)
- In Visual Studio Installer, install `.NET desktop development` and `Desktop development with C++` workloads.
	Otherwise, you will get the warning message below
	
	![Setup Warning](./Documentation/Images/ProjectSetupWarning.png)

### IDE Support
- Visual Studio 2026
- Rider

## Project Setup
1. Run `GenerateProject.bat`
2. Open `MortarEngine.slnx`
3. Set `Editor` or `Engine` as startup and run

Note: At the current stage of development, the engine doesnt have a proper project system yet. Look at how `EOC` project is links against `Engine`.

## Build modes (SKUs)
The engine is built as one of two SKUs, chosen when the project files are generated, one configuration each:

| Configuration | SKU | Mode in code | Output |
|---|---|---|---|
| `Debug`, `Release`, `Retail` | Game | EngineMode | the game executable |
| `Debug Editor`, `Release Editor` | Editor | ToolMode | a library, linked by Hazelnut |

ToolMode is the same engine with the editor code compiled in. The source is split the same way, like Unreal's Runtime and Editor:

| Folder | Built by | Rule |
|---|---|---|
| `Engine/Source/Runtime/` | both SKUs | Never includes anything from `Source/Editor`. |
| `Engine/Source/Editor/` | ToolMode only | Uses Runtime. Every header starts with `EDITOR_ONLY_HEADER();`, so a Runtime file that includes one fails to compile in EngineMode. |

`Source/Editor` is the ToolMode half of the engine (writing projects, user preferences, the ImGui editor helpers). Hazelnut (`Hazelnut/`) is the editor's UI, built on top of it.

The build defines `MORTAR_WITH_EDITOR` as `1` (ToolMode) or `0` (EngineMode), always, and `Engine/Source/Runtime/Core/Build/BuildMode.h` builds on it. A Runtime file sometimes has to know the mode. Keep that small, and pick the form by what the code needs:

```cpp
#include "Build/BuildMode.h"

// Code that exists in both modes and behaves differently: the other branch is still checked by the compiler.
ImGuiSpec.bShowDemoWindow = IsEngineMode();
if constexpr (IsToolMode()) { /* reads uncooked data */ } else { /* reads cooked data */ }

// Code that names an editor type belongs in Source/Editor. When that costs more than it is worth:
#if MORTAR_WITH_EDITOR
    // compiled in ToolMode only
#endif
IF_EDITOR(/* the same, for a statement or two */)
```

Not to be confused with the platform folders (`Platform/<Name>/`): the two are independent.

## Platforms
Each platform is a folder of `Engine/Build/Target/Platform` (`Windows`, `Linux`, `PS5`, `XboxSeries`, `Switch`) that holds its settings. `Engine/Source/**/Platform/<Name>/` holds its code, which builds on that platform only.

The platforms share one `Engine` project. Pick the platform in Visual Studio's platform dropdown (`x64` is Windows, then `Linux`, ...): only the configurations of that platform are active, with its own defines and output folder (`Binaries/<platform>/<configuration>`). Each platform defines `MORTAR_PLATFORM_<NAME>` (`MORTAR_PLATFORM_WINDOWS`, `MORTAR_PLATFORM_LINUX`, `MORTAR_PLATFORM_XBOX_SERIES`, ...), so code that differs between platforms goes behind it:

```cpp
#ifdef MORTAR_PLATFORM_LINUX
    // Linux only
#endif
```

In the project itself, the configurations of a platform other than Windows are named after it (`Debug Linux`): Linux and Windows are both `x64` to Visual Studio, which needs the names to differ.

`GenerateProjectFiles.bat` generates Windows. Ask for other platforms by name:

```
GenerateProjectFiles.bat "/platforms('Windows','Linux')"
```

- Linux is not generated yet: the shared third party libraries only have win64 targets, so asking for it fails to generate (see `Linux.sharpmake.cs`). Visual Studio needs the `Linux and embedded development with C++` workload to load Linux projects.
- PS5, XboxSeries and Switch need the Sharpmake platform extension of their SDK (under NDA). Without it, asking for them is an error.

### Adding a platform
Add a folder such as `Platform/Switch/Switch.sharpmake.cs`:

```csharp
public class Switch : IEnginePlatform
{
    public string Name { get { return "Switch"; } }
    public Platform? FindSharpmakePlatform() { return EnginePlatformRegistry.FindBuiltIn(Platform.nx); }
    public void Configure(Project.Configuration conf, EngineTarget target) { /* SDK settings */ }
}
```

There is no list to edit: `EnginePlatformRegistry` finds the class. `Name` and `FindSharpmakePlatform` are the only members a platform must implement (a pure virtual function, `= 0` in C++). The others have a default, replaced by declaring a public member with the same name: `EnabledByDefault`, `DevEnv`, `GameOptimizations`, `EditorOptimizations`, `SolutionPlatformName`, `Define`, and the hooks `Configure`, `ConfigureGame` and `ConfigureEditor`.

A misspelled name is not an error, the platform just keeps the default. If a setting seems ignored, check the spelling first.
