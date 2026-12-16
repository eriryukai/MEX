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

