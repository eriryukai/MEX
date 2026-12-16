#include "Project.h"

Project::Project()
{
}

Project::~Project()
{
}

void Project::SetActive(std::shared_ptr<Project> project)
{
	if (s_ActiveProject)
	{
		// Shutdown
	}

	s_ActiveProject = project;
	if (s_ActiveProject)
	{
		// Initialize
	}
}

void Project::OnSerialized()
{
}

void Project::OnDeserialized()
{
}