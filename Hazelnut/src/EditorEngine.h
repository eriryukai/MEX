#pragma once

#include "Panels/ProjectSettingsWindow.h"

#include "Engine/Engine.h"
#include "UserPreferences.h"

#include <cstdint>
#include <filesystem>
#include <memory>
#include <string>

enum class WindowAction
{
	None = 0, Minimize, Maximize, Restore
};

class EditorEngine : public Engine
{
public:
	EditorEngine(const std::shared_ptr<UserPreferences>& userPreferences);
	virtual ~EditorEngine() override;

	virtual void Initialize() override;
	virtual void Tick(float DeltaTime) override;
	virtual void Uninitialize() override;

	virtual void OnImGuiRender() override;

	void OpenProject();
	void OpenProject(const std::filesystem::path& filepath);

	void CreateProject(std::filesystem::path projectPath, const std::string& projectName);
	void SaveProject();
	void CloseProject(bool unloadProject = true);
private:
	void UpdateWindowTitle();

	void UI_DrawMenubar();
	// Returns titlebar height
	float UI_DrawTitlebar();
	bool UI_TitleBarHitTest(int x, int y) const;

	// Shown instead of a project when none is open
	void UI_DrawProjectBrowser();

	// Popups
	void UI_ShowNewProjectPopup();

	// Opens the project at the end of the current frame, when nothing is using the active project anymore
	void QueueOpenProject(const std::filesystem::path& filepath);
	void AddRecentProject(const std::string& name, const std::filesystem::path& filepath);
private:
	std::shared_ptr<UserPreferences> m_UserPreferences;

	ProjectSettingsWindow m_ProjectSettingsWindow;
	bool m_ShowProjectSettings = false;

	bool m_TitleBarHovered = false;
	uint32_t m_TitleBarActiveColor;
	WindowAction m_PendingWindowAction = WindowAction::None;
};
