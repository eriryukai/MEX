#include "ProjectSettingsWindow.h"

#include "ImGui/ImGuiEx.h"

#include "ProjectWriter.h"

#include <filesystem>

static bool s_SerializeProject = false;

// The file the project was loaded from, which is where its settings are saved back to.
static std::filesystem::path GetProjectFilePath(const ProjectConfig& config)
{
	return std::filesystem::path(config.ProjectDirectory) / config.ProjectFileName;
}

ProjectSettingsWindow::ProjectSettingsWindow()
{
}

ProjectSettingsWindow::~ProjectSettingsWindow()
{
}

void ProjectSettingsWindow::OnImGuiRender(bool& isOpen)
{
	if (m_Project == nullptr)
	{
		isOpen = false;
		return;
	}

	if (ImGui::Begin("Project Settings", &isOpen))
	{
		RenderGeneralSettings();

		if (!isOpen)
			OnClose();
	}

	ImGui::End();

	if (s_SerializeProject)
	{
		ProjectWriter writer(m_Project);
		writer.Write(GetProjectFilePath(m_Project->GetConfig()));
		s_SerializeProject = false;
	}
}

void ProjectSettingsWindow::OnProjectChanged(const std::shared_ptr<Project>& project)
{
	m_Project = project;
}

void ProjectSettingsWindow::OnClose()
{
	// Serialize on close

	ProjectWriter writer(m_Project);
	writer.Write(GetProjectFilePath(m_Project->GetConfig()));
	s_SerializeProject = false;
}

void ProjectSettingsWindow::RenderGeneralSettings()
{
	ImGui::PushID("GeneralSettings");
	if (ImGuiEx::PropertyGridHeader("General"))
	{
		ImGuiEx::BeginPropertyGrid();

		{
			ImGuiEx::ScopedDisable disable;
			ImGuiEx::Property("Name", m_Project->GetConfig().Name);
			ImGuiEx::Property("Asset Directory", m_Project->GetConfig().AssetDirectory);
			ImGuiEx::Property("Project Directory", m_Project->GetConfig().ProjectDirectory);
		}

		if (ImGuiEx::Property("Auto-save", m_Project->GetConfig().EnableAutoSave))
			s_SerializeProject = true;

		if (ImGuiEx::PropertySlider("Auto save interval (seconds)", m_Project->GetConfig().AutoSaveIntervalSeconds, 60, 7200)) // 1 minute to 2 hours allowed range for auto-save.  Somewhat arbitrary...
			s_SerializeProject = true;

		ImGuiEx::EndPropertyGrid();
		ImGui::TreePop();
	}
	else
		ImGuiEx::ShiftCursorY(-(ImGui::GetStyle().ItemSpacing.y + 1.0f));

	ImGui::PopID();
}
