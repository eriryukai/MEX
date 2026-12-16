#pragma once

#include <cassert>
#include <filesystem>
#include <format>
#include <memory>
#include <string>

struct ProjectConfig
{
	std::string Name;

	std::string AssetDirectory = "Content";
	bool EnableAutoSave = false;
	int AutoSaveIntervalSeconds = 300;

	// Not serialized
	std::string ProjectFileName;
	std::string ProjectDirectory;
};

class Project
{
public:
	Project();
	~Project();

	const ProjectConfig& GetConfig() const { return m_Config; }
	ProjectConfig& GetConfig() { return m_Config; }

	// Called by whoever wrote the project to its file, once it did.
	void OnSerialized();

	static std::shared_ptr<Project> GetActive() { return s_ActiveProject; }
	static void SetActive(std::shared_ptr<Project> project);

	static const std::string& GetProjectName()
	{
		assert(s_ActiveProject);
		return s_ActiveProject->GetConfig().Name;
	}

	static std::filesystem::path GetProjectDirectory()
	{
		assert(s_ActiveProject);
		return s_ActiveProject->GetConfig().ProjectDirectory;
	}

	std::filesystem::path GetAssetDirectory() const
	{
		return std::filesystem::path(GetConfig().ProjectDirectory) / GetConfig().AssetDirectory;
	}

	static std::filesystem::path GetActiveAssetDirectory()
	{
		assert(s_ActiveProject);
		return s_ActiveProject->GetAssetDirectory();
	}
private:
	void OnDeserialized();

private:
	ProjectConfig m_Config;

	friend class ProjectSerializer;

	inline static std::shared_ptr<Project> s_ActiveProject;
};