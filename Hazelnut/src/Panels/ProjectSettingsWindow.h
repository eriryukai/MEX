#pragma once

#include "Project.h"

#include <memory>

// Hazel's Project Settings panel, reduced to the settings the project system has today.
class ProjectSettingsWindow
{
public:
	ProjectSettingsWindow();
	~ProjectSettingsWindow();

	void OnImGuiRender(bool& isOpen);
	void OnProjectChanged(const std::shared_ptr<Project>& project);
private:
	void OnClose();

	void RenderGeneralSettings();
private:
	std::shared_ptr<Project> m_Project;
};
