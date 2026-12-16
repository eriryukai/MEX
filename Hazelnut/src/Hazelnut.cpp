#include "EditorEngine.h"

#include "Application.h"
#include "Build/BuildMode.h"
#include "FileSystem.h"
#include "UserPreferences.h"

#include <filesystem>
#include <memory>
#include <string>
#include <string_view>

// Hazelnut is the editor, so it is ToolMode by definition. Sharpmake only makes it for the Editor SKU, this is what
// says so to the compiler.
static_assert(IsToolMode(), "Hazelnut only builds as ToolMode: its project exists for the Editor SKU only.");

class HazelnutApplication : public Application
{
public:
	HazelnutApplication(const ApplicationSpecification& specification, std::string_view projectPath)
		: Application(specification), m_ProjectPath(projectPath), m_UserPreferences(std::make_shared<UserPreferences>())
	{
	}

protected:
	virtual std::unique_ptr<Engine> CreateEngine() override
	{
		// Persistent Storage
		{
			m_PersistentStoragePath = FileSystem::GetPersistentStoragePath() / "Hazelnut";

			if (!FileSystem::Exists(m_PersistentStoragePath))
				FileSystem::CreateDirectory(m_PersistentStoragePath);
		}

		// User Preferences
		{
			UserPreferencesSerializer serializer(m_UserPreferences);
			if (!FileSystem::Exists(m_PersistentStoragePath / "UserPreferences.yaml"))
				serializer.Serialize(m_PersistentStoragePath / "UserPreferences.yaml");
			else
				serializer.Deserialize(m_PersistentStoragePath / "UserPreferences.yaml");

			// The project given on the command line is opened at startup.
			// Without one the editor starts in its project browser.
			m_UserPreferences->StartupProject = m_ProjectPath;
		}

		return std::make_unique<EditorEngine>(m_UserPreferences);
	}

private:
	std::string m_ProjectPath;
	std::filesystem::path m_PersistentStoragePath;
	std::shared_ptr<UserPreferences> m_UserPreferences;
};

Application* CreateApplication(int ArgumentCount, char** Arguments)
{
	// Arguments are UTF-8. Arguments[0] is the executable, Arguments[1] an optional project file.
	std::string_view projectPath;
	if (ArgumentCount > 1)
		projectPath = Arguments[1];

	ApplicationSpecification specification;
	specification.Window.SetTitle("Hazelnut");
	specification.Window.SetWidth(1600);
	specification.Window.SetHeight(900);
	specification.Window.SetStartMaximized(true);
	specification.Window.SetResizable(true);
	// The editor draws its own title bar (EditorEngine::UI_DrawTitlebar).
	specification.Window.SetDecorated(false);
	specification.VSync = true;
	specification.bEnabledImGui = true;

	return new HazelnutApplication(specification, projectPath);
}
