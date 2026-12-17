// Copyright CreationArtStudios and eriryukhai. All Rights Reserved.

#include "Project.h"
#include "ProjectSerializer.h"

#include <cstdint>
#include <exception>
#include <filesystem>
#include <memory>
#include <string>
#include <system_error>

/*
 * The project functions the C# editor calls through P/Invoke (Editor\Source\Native\EngineInterop.cs).
 *
 * The engine's own Project and ProjectSerializer do the work, so a project reads and writes exactly as it does
 * in the engine and in Hazelnut. Everything is called from the editor's UI thread.
 *
 * An exception must not leave this file: the caller is C#. A function that can fail returns 1 or 0, and
 * MortarEditor_GetLastError says why it failed.
 */
#define ME_EDITOR_API extern "C" __declspec(dllexport)

// Mirrored by NativeProject in EngineInterop.cs. The strings belong to this DLL and are valid until the next call.
struct SEditorProject
{
	const wchar_t* FilePath;
	const char* Name;
	const char* AssetDirectory;
	int32_t bAutoSave;
	int32_t AutoSaveIntervalSeconds;
};

static std::string GLastError;
static std::wstring GProjectFilePath;

static constexpr const char* GUnsupportedPath =
	"The engine does not support some of the characters in this path yet. Use a name and folder with characters from the Windows system language.";

template <typename FunctionType>
static int32_t RunGuarded(FunctionType Function)
{
	GLastError.clear();

	try
	{
		return Function() ? 1 : 0;
	}
	catch (const std::exception& Exception)
	{
		GLastError = Exception.what();
	}
	catch (...)
	{
		GLastError = "The engine failed for an unknown reason.";
	}

	return 0;
}

// The engine keeps a project's path as text in the Windows code page, so some characters cannot be stored.
static bool CanStorePath(const std::filesystem::path& Path)
{
	try
	{
		return std::filesystem::path(Path.string()) == Path;
	}
	catch (const std::system_error&)
	{
		return false;
	}
}

static bool OpenProject(const std::filesystem::path& FilePath)
{
	if (!std::filesystem::exists(FilePath))
	{
		GLastError = "The project file does not exist.";
		return false;
	}

	if (!CanStorePath(FilePath))
	{
		GLastError = GUnsupportedPath;
		return false;
	}

	// Load first: when the file cannot be read, the project that is open stays open.
	std::shared_ptr<Project> NewProject = std::make_shared<Project>();
	ProjectSerializer Serializer(NewProject);
	if (!Serializer.Deserialize(FilePath))
	{
		GLastError = "The file is not a valid project file.";
		return false;
	}

	Project::SetActive(NewProject);
	GProjectFilePath = std::filesystem::absolute(FilePath).wstring();
	return true;
}

// The serializer does not report a failed write, so read the file back and compare.
static bool WriteProject(const std::shared_ptr<Project>& InProject, const std::filesystem::path& FilePath)
{
	ProjectSerializer Writer(InProject);
	Writer.Serialize(FilePath);

	std::shared_ptr<Project> Written = std::make_shared<Project>();
	ProjectSerializer Reader(Written);
	const ProjectConfig& Expected = InProject->GetConfig();
	const ProjectConfig& Actual = Written->GetConfig();
	if (Reader.Deserialize(FilePath)
		&& Actual.Name == Expected.Name
		&& Actual.AssetDirectory == Expected.AssetDirectory
		&& Actual.EnableAutoSave == Expected.EnableAutoSave
		&& Actual.AutoSaveIntervalSeconds == Expected.AutoSaveIntervalSeconds)
	{
		return true;
	}

	GLastError = "The project file could not be written.";
	return false;
}

ME_EDITOR_API const char* MortarEditor_GetLastError()
{
	return GLastError.c_str();
}

ME_EDITOR_API int32_t MortarEditor_OpenProject(const wchar_t* FilePath)
{
	return RunGuarded([&]() { return OpenProject(FilePath); });
}

// Creates Location\Name\Name.mproj and the project's asset folder, then opens the project.
ME_EDITOR_API int32_t MortarEditor_CreateProject(const wchar_t* Location, const wchar_t* FolderName, const char* Name)
{
	return RunGuarded([&]()
	{
		const std::filesystem::path ProjectFolder = std::filesystem::path(Location) / FolderName;
		if (std::filesystem::exists(ProjectFolder) && !std::filesystem::is_empty(ProjectFolder))
		{
			GLastError = "That folder already exists and is not empty.";
			return false;
		}

		const std::filesystem::path FilePath = ProjectFolder / (std::wstring(FolderName) + L".mproj");
		if (!CanStorePath(FilePath))
		{
			GLastError = GUnsupportedPath;
			return false;
		}

		std::filesystem::create_directories(ProjectFolder);

		std::shared_ptr<Project> NewProject = std::make_shared<Project>();
		NewProject->GetConfig().Name = Name;

		if (!WriteProject(NewProject, FilePath) || !OpenProject(FilePath))
		{
			return false;
		}

		std::filesystem::create_directories(ProjectFolder / NewProject->GetConfig().AssetDirectory);
		return true;
	});
}

ME_EDITOR_API void MortarEditor_CloseProject()
{
	Project::SetActive(nullptr);
	GProjectFilePath.clear();
}

ME_EDITOR_API int32_t MortarEditor_GetProject(SEditorProject* OutProject)
{
	const std::shared_ptr<Project> ActiveProject = Project::GetActive();
	if (!ActiveProject)
	{
		GLastError = "No project is open.";
		return 0;
	}

	const ProjectConfig& Config = ActiveProject->GetConfig();
	OutProject->FilePath = GProjectFilePath.c_str();
	OutProject->Name = Config.Name.c_str();
	OutProject->AssetDirectory = Config.AssetDirectory.c_str();
	OutProject->bAutoSave = Config.EnableAutoSave ? 1 : 0;
	OutProject->AutoSaveIntervalSeconds = Config.AutoSaveIntervalSeconds;
	return 1;
}

// Changes the settings of the open project and writes them to its file. On failure the project keeps its old settings.
ME_EDITOR_API int32_t MortarEditor_SaveProjectSettings(int32_t bAutoSave, int32_t AutoSaveIntervalSeconds)
{
	return RunGuarded([&]()
	{
		const std::shared_ptr<Project> ActiveProject = Project::GetActive();
		if (!ActiveProject)
		{
			GLastError = "No project is open.";
			return false;
		}

		ProjectConfig& Config = ActiveProject->GetConfig();
		const ProjectConfig PreviousConfig = Config;
		Config.EnableAutoSave = bAutoSave != 0;
		Config.AutoSaveIntervalSeconds = AutoSaveIntervalSeconds;

		bool bWritten = false;
		try
		{
			bWritten = WriteProject(ActiveProject, GProjectFilePath);
		}
		catch (...)
		{
			Config = PreviousConfig;
			throw;
		}

		if (!bWritten)
		{
			Config = PreviousConfig;
		}
		return bWritten;
	});
}
