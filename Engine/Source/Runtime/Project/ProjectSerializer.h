#pragma once

#include "Project.h"
#include <string>

class ProjectSerializer
{
public:
	ProjectSerializer(std::shared_ptr<Project> project);

	// Writing a project is the editor's job, see ProjectWriter in Source\Editor.
	bool Deserialize(const std::filesystem::path& filepath);
private:
	std::shared_ptr<Project> m_Project;
};
