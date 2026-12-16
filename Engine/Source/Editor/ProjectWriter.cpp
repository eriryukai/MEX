#include "ProjectWriter.h"

#include "yaml-cpp/yaml.h"

#include <fstream>
#include <print>

ProjectWriter::ProjectWriter(std::shared_ptr<Project> project)
	: m_Project(project)
{
}

void ProjectWriter::Write(const std::filesystem::path& filepath)
{
	const ProjectConfig& config = m_Project->GetConfig();

	YAML::Emitter out;
	out << YAML::BeginMap;
	out << YAML::Key << "Project" << YAML::Value;
	{
		out << YAML::BeginMap;
		out << YAML::Key << "Name" << YAML::Value << config.Name;
		out << YAML::Key << "AssetDirectory" << YAML::Value << config.AssetDirectory;
		out << YAML::Key << "AutoSave" << YAML::Value << config.EnableAutoSave;
		out << YAML::Key << "AutoSaveInterval" << YAML::Value << config.AutoSaveIntervalSeconds;
		out << YAML::EndMap;
	}
	out << YAML::EndMap;

	std::ofstream fout(filepath);
	if (!fout)
	{
		std::print("[Project] Failed to write project file '{}'.\n", filepath.string());
		return;
	}
	fout << out.c_str();

	m_Project->OnSerialized();
}
