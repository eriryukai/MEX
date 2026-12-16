#include "ProjectSerializer.h"
#include "yaml-cpp/yaml.h"
#include <filesystem>
#include <fstream>
#include <print>
#include <sstream>

ProjectSerializer::ProjectSerializer(std::shared_ptr<Project> project)
	: m_Project(project)
{
}

bool ProjectSerializer::Deserialize(const std::filesystem::path& filepath)
{
	std::ifstream stream(filepath);
	if (!stream)
	{
		std::print("[Project] Failed to open project file '{}'.\n", filepath.string());
		return false;
	}

	std::stringstream strStream;
	strStream << stream.rdbuf();

	// yaml-cpp reports malformed documents and wrongly typed values by throwing.
	try
	{
		YAML::Node data = YAML::Load(strStream.str());
		if (!data.IsMap() || !data["Project"])
			return false;

		YAML::Node rootNode = data["Project"];
		if (!rootNode.IsMap() || !rootNode["Name"])
			return false;

		ProjectConfig& config = m_Project->m_Config;
		config.Name = rootNode["Name"].as<std::string>();

		config.AssetDirectory = rootNode["AssetDirectory"].as<std::string>(config.AssetDirectory);

		// Keep the location absolute, so that saving does not depend on the working directory.
		std::filesystem::path projectPath = std::filesystem::absolute(filepath);
		config.ProjectFileName = projectPath.filename().string();
		config.ProjectDirectory = projectPath.parent_path().string();

		config.EnableAutoSave = rootNode["AutoSave"].as<bool>(false);
		config.AutoSaveIntervalSeconds = rootNode["AutoSaveInterval"].as<int>(300);
	}
	catch (const YAML::Exception& exception)
	{
		std::print("[Project] Failed to parse project file '{}': {}\n", filepath.string(), exception.what());
		return false;
	}

	m_Project->OnDeserialized();
	return true;
}
