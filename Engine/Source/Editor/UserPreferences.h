#pragma once

#include "Build/BuildMode.h"
#include "Project.h"

#include <ctime>
#include <filesystem>
#include <functional>
#include <map>
#include <memory>
#include <string>

EDITOR_ONLY_HEADER();

struct RecentProject
{
	std::string Name;
	std::string FilePath;
	time_t LastOpened = 0;
};

struct UserPreferences
{
	bool ShowWelcomeScreen = true;
	std::string StartupProject;
	std::map<time_t, RecentProject, std::greater<time_t>> RecentProjects;

	// Not Serialized
	std::string FilePath;
};

class UserPreferencesSerializer
{
public:
	UserPreferencesSerializer(const std::shared_ptr<UserPreferences>& preferences);
	~UserPreferencesSerializer();

	void Serialize(const std::filesystem::path& filepath);
	void Deserialize(const std::filesystem::path& filepath);

private:
	std::shared_ptr<UserPreferences> m_Preferences;
};