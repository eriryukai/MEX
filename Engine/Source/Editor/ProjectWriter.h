// Copyright CreationArtStudios and eriryukhai. All Rights Reserved.

#pragma once

#include "Build/BuildMode.h"
#include "Project.h"

#include <filesystem>
#include <memory>

EDITOR_ONLY_HEADER();

// Writes a project file. Reading one is ProjectSerializer, in Runtime, because the game loads projects too.
// Only the editor writes them.
class ProjectWriter
{
public:
	ProjectWriter(std::shared_ptr<Project> project);

	void Write(const std::filesystem::path& filepath);
private:
	std::shared_ptr<Project> m_Project;
};
