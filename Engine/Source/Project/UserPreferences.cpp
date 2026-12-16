#include "UserPreferences.h"
#include "yaml-cpp/yaml.h"
#include <fstream>
#include <print>
#include <sstream>

UserPreferencesSerializer::UserPreferencesSerializer(const std::shared_ptr<UserPreferences>& preferences)
	: m_Preferences(preferences)
{
}

UserPreferencesSerializer::~UserPreferencesSerializer()
{
}

void UserPreferencesSerializer::Serialize(const std::filesystem::path& filepath)
{
	YAML::Emitter out;
	out << YAML::BeginMap;
	out << YAML::Key << "UserPrefs" << YAML::Value;
	{
		out << YAML::BeginMap;
		out << YAML::Key << "ShowWelcomeScreen" << YAML::Value << m_Preferences->ShowWelcomeScreen;

		if (!m_Preferences->StartupProject.empty())
			out << YAML::Key << "StartupProject" << YAML::Value << m_Preferences->StartupProject;

		{
			out << YAML::Key << "RecentProjects";
			out << YAML::Value << YAML::BeginSeq;
			for (const auto&[lastOpened, projectConfig] : m_Preferences->RecentProjects)
			{
				out << YAML::BeginMap;
				out << YAML::Key << "Name" << YAML::Value << projectConfig.Name;
				out << YAML::Key << "ProjectPath" << YAML::Value << projectConfig.FilePath;
				out << YAML::Key << "LastOpened" << YAML::Value << projectConfig.LastOpened;
				out << YAML::EndMap;
			}
			out << YAML::EndSeq;
		}

		out << YAML::EndMap;
	}
	out << YAML::EndMap;

	m_Preferences->FilePath = filepath.string();

	std::ofstream fout(filepath);
	if (!fout)
	{
		std::print("[UserPreferences] Failed to write '{}'.\n", filepath.string());
		return;
	}
	fout << out.c_str();
}

void UserPreferencesSerializer::Deserialize(const std::filesystem::path& filepath)
{
	// Later saves go back to this file, whether or not it could be read.
	m_Preferences->FilePath = filepath.string();

	std::ifstream stream(filepath);
	if (!stream)
	{
		std::print("[UserPreferences] Failed to open '{}'.\n", filepath.string());
		return;
	}

	std::stringstream strStream;
	strStream << stream.rdbuf();

	// yaml-cpp reports malformed documents and wrongly typed values by throwing.
	// The preferences are optional: on any error keep what was read so far.
	try
	{
		YAML::Node data = YAML::Load(strStream.str());
		if (!data.IsMap() || !data["UserPrefs"])
			return;

		YAML::Node rootNode = data["UserPrefs"];
		m_Preferences->ShowWelcomeScreen = rootNode["ShowWelcomeScreen"].as<bool>(true);
		m_Preferences->StartupProject = rootNode["StartupProject"] ? rootNode["StartupProject"].as<std::string>() : "";

		for (auto recentProject : rootNode["RecentProjects"])
		{
			if (!recentProject["Name"] || !recentProject["ProjectPath"])
				continue;

			RecentProject entry;
			entry.Name = recentProject["Name"].as<std::string>();
			entry.FilePath = recentProject["ProjectPath"].as<std::string>();
			entry.LastOpened = recentProject["LastOpened"] ? recentProject["LastOpened"].as<time_t>() : time(NULL);

			// The list is keyed by time: do not let two entries with the same timestamp overwrite each other.
			while (m_Preferences->RecentProjects.find(entry.LastOpened) != m_Preferences->RecentProjects.end())
				entry.LastOpened--;

			m_Preferences->RecentProjects[entry.LastOpened] = entry;
		}
	}
	catch (const YAML::Exception& exception)
	{
		std::print("[UserPreferences] Failed to parse '{}': {}\n", filepath.string(), exception.what());
	}
}
