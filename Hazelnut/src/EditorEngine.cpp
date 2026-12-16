#include "EditorEngine.h"

#include "Application.h"
#include "FileSystem.h"
#include "OS/Window/Window.h"
#include "Project.h"
#include "ProjectSerializer.h"
#include "ProjectWriter.h"

#include "ImGui/ImGuiEx.h"

#include <cstdio>
#include <cstring>
#include <ctime>
#include <filesystem>
#include <format>
#include <fstream>
#include <print>
#include <sstream>
#include <string>
#include <system_error>

#define MAX_PROJECT_NAME_LENGTH 255
#define MAX_PROJECT_FILEPATH_LENGTH 512

// Text buffers behind the ImGui input fields. Like everything ImGui shows, they hold UTF-8.
static char* s_ProjectNameBuffer = new char[MAX_PROJECT_NAME_LENGTH];
static char* s_OpenProjectFilePathBuffer = new char[MAX_PROJECT_FILEPATH_LENGTH];
static char* s_NewProjectFilePathBuffer = new char[MAX_PROJECT_FILEPATH_LENGTH];

// The configuration this editor was built in, shown in the title bar.
#if defined(MORTAR_CONFIGURATION_DEBUG)
	#define HAZELNUT_BUILD_CONFIG_NAME "Debug"
#elif defined(MORTAR_CONFIGURATION_RELEASE)
	#define HAZELNUT_BUILD_CONFIG_NAME "Release"
#else
	#define HAZELNUT_BUILD_CONFIG_NAME "Retail"
#endif

//
// ImGui text is UTF-8, while std::filesystem::path reads a plain std::string in the active
// code page. Paths that go to or come from ImGui are converted explicitly.
//
static std::filesystem::path PathFromUtf8(const std::string& utf8)
{
	return std::filesystem::path(std::u8string(utf8.begin(), utf8.end()));
}

static std::string PathToUtf8(const std::filesystem::path& path)
{
	const std::u8string utf8 = path.u8string();
	return std::string(utf8.begin(), utf8.end());
}

static void ReplaceToken(std::string& str, const char* token, const std::string& value)
{
	size_t pos = 0;
	while ((pos = str.find(token, pos)) != std::string::npos)
	{
		str.replace(pos, strlen(token), value);
		pos += value.length();
	}
}

// Why a project cannot be created from what is typed in the New Project dialog, or nullptr if it can.
static const char* GetNewProjectProblem(const std::string& projectName, const std::string& projectLocation)
{
	if (projectName.empty())
		return "Enter a project name.";

	// The name becomes a folder and a file name.
	if (projectName.find_first_of("\\/:*?\"<>|") != std::string::npos)
		return "The project name cannot contain any of these characters: \\ / : * ? \" < > |";

	if (projectLocation.empty())
		return "Choose a project location.";

	std::error_code errorCode;
	const std::filesystem::path projectPath = PathFromUtf8(projectLocation) / PathFromUtf8(projectName);
	if (std::filesystem::exists(projectPath, errorCode) && !std::filesystem::is_empty(projectPath, errorCode))
		return "That folder already exists and is not empty.";

	return nullptr;
}

// Colour of a title bar button drawn over the last item, following its hovered / pressed state.
static ImU32 GetButtonColour(ImU32 colourNormal, ImU32 colourHovered, ImU32 colourPressed)
{
	if (ImGui::IsItemActive())
		return colourPressed;

	if (ImGui::IsItemHovered())
		return colourHovered;

	return colourNormal;
}

EditorEngine::EditorEngine(const std::shared_ptr<UserPreferences>& userPreferences)
	: m_UserPreferences(userPreferences)
{
	for (auto it = m_UserPreferences->RecentProjects.begin(); it != m_UserPreferences->RecentProjects.end(); )
	{
		std::error_code errorCode;
		if (!std::filesystem::exists(it->second.FilePath, errorCode))
			it = m_UserPreferences->RecentProjects.erase(it);
		else
			it++;
	}

	m_TitleBarActiveColor = Colors::Theme::titlebarGreen;
}

EditorEngine::~EditorEngine()
{
}

void EditorEngine::Initialize()
{
	Engine::Initialize();

	memset(s_ProjectNameBuffer, 0, MAX_PROJECT_NAME_LENGTH);
	memset(s_OpenProjectFilePathBuffer, 0, MAX_PROJECT_FILEPATH_LENGTH);
	memset(s_NewProjectFilePathBuffer, 0, MAX_PROJECT_FILEPATH_LENGTH);

	// The editor window has no native title bar. The OS asks, through this callback,
	// whether the cursor is on the one drawn by UI_DrawTitlebar.
	Application::Get().GetWindow()->SetTitlebarHitTestCallback([this](int x, int y) { return UI_TitleBarHitTest(x, y); });

	if (!m_UserPreferences->StartupProject.empty())
		OpenProject(PathFromUtf8(m_UserPreferences->StartupProject));

	UpdateWindowTitle();
}

void EditorEngine::Uninitialize()
{
	CloseProject();

	Application::Get().GetWindow()->SetTitlebarHitTestCallback(nullptr);

	Engine::Uninitialize();
}

void EditorEngine::Tick(float DeltaTime)
{
	Engine::Tick(DeltaTime);

	if (m_PendingWindowAction != WindowAction::None)
	{
		Window* window = Application::Get().GetWindow();
		switch (m_PendingWindowAction)
		{
			case WindowAction::Minimize:
				window->Minimize();
				break;

			case WindowAction::Maximize:
				window->Maximize();
				break;

			case WindowAction::Restore:
				window->Restore();
				break;

			default:
				break;
		}

		m_PendingWindowAction = WindowAction::None;
	}
}

void EditorEngine::UpdateWindowTitle()
{
	const std::shared_ptr<Project> project = Project::GetActive();
	const std::string title = project ? std::format("{0} - Hazelnut", project->GetConfig().Name) : std::string("Hazelnut");
	Application::Get().GetWindow()->SetTitle(title);
}

void EditorEngine::UI_DrawMenubar()
{
	const ImRect menuBarRect = { ImGui::GetCursorPos(), { ImGui::GetContentRegionAvail().x + ImGui::GetCursorScreenPos().x, ImGui::GetFrameHeightWithSpacing() } };

	ImGui::BeginGroup();

	if (ImGuiEx::BeginMenuBar(menuBarRect))
	{
		bool menuOpen = ImGui::IsPopupOpen("##menubar", ImGuiPopupFlags_AnyPopupId);

		if (menuOpen)
		{
			const ImU32 colActive = ImGuiEx::ColourWithSaturation(Colors::Theme::accent, 0.5f);
			ImGui::PushStyleColor(ImGuiCol_Header, colActive);
			ImGui::PushStyleColor(ImGuiCol_HeaderHovered, colActive);
		}

		auto popItemHighlight = [&menuOpen]
		{
			if (menuOpen)
			{
				ImGui::PopStyleColor(3);
				menuOpen = false;
			}
		};

		auto pushDarkTextIfActive = [](const char* menuName)
		{
			if (ImGui::IsPopupOpen(menuName))
			{
				ImGui::PushStyleColor(ImGuiCol_Text, Colors::Theme::backgroundDark);
				return true;
			}
			return false;
		};

		const ImU32 colHovered = IM_COL32(0, 0, 0, 80);

		{
			bool colourPushed = pushDarkTextIfActive("File");

			if (ImGui::BeginMenu("File"))
			{
				popItemHighlight();
				colourPushed = false;

				ImGui::PushStyleColor(ImGuiCol_HeaderHovered, colHovered);

				if (ImGui::MenuItem("Create Project..."))
					UI_ShowNewProjectPopup();
				if (ImGui::MenuItem("Open Project...", "Ctrl+O"))
					OpenProject();
				if (ImGui::BeginMenu("Open Recent"))
				{
					int i = 0;
					for (auto it = m_UserPreferences->RecentProjects.begin(); it != m_UserPreferences->RecentProjects.end(); it++)
					{
						if (i >= 10)
							break;

						// Two projects may share a name: keep the menu item IDs distinct.
						ImGui::PushID(i);
						const bool clicked = ImGui::MenuItem(it->second.Name.c_str());
						ImGui::PopID();

						if (clicked)
						{
							// stash filepath away and defer actual opening of project until it is "safe" to do so
							QueueOpenProject(std::filesystem::path(it->second.FilePath));
							break;
						}

						i++;
					}
					ImGui::EndMenu();
				}
				if (ImGui::MenuItem("Save Project", nullptr, false, Project::GetActive() != nullptr))
					SaveProject();

				ImGui::Separator();
				if (ImGui::MenuItem("Exit", "Alt + F4"))
					Application::Get().Close();

				ImGui::PopStyleColor();
				ImGui::EndMenu();
			}

			if (colourPushed)
				ImGui::PopStyleColor();
		}

		{
			bool colourPushed = pushDarkTextIfActive("Edit");

			if (ImGui::BeginMenu("Edit"))
			{
				popItemHighlight();
				colourPushed = false;

				ImGui::PushStyleColor(ImGuiCol_HeaderHovered, colHovered);

				if (ImGui::MenuItem("Project Settings", nullptr, m_ShowProjectSettings, Project::GetActive() != nullptr))
					m_ShowProjectSettings = !m_ShowProjectSettings;

				ImGui::PopStyleColor();
				ImGui::EndMenu();
			}

			if (colourPushed)
				ImGui::PopStyleColor();
		}

		if (menuOpen)
			ImGui::PopStyleColor(2);
	}
	ImGuiEx::EndMenuBar();

	ImGui::EndGroup();
}

float EditorEngine::UI_DrawTitlebar()
{
	const float titlebarHeight = 57.0f;
	const ImVec2 windowPadding = ImGui::GetCurrentWindow()->WindowPadding;

	ImGui::SetCursorPos(ImVec2(windowPadding.x, windowPadding.y));
	const ImVec2 titlebarMin = ImGui::GetCursorScreenPos();
	const ImVec2 titlebarMax = { ImGui::GetCursorScreenPos().x + ImGui::GetWindowWidth() - windowPadding.y * 2.0f,
								 ImGui::GetCursorScreenPos().y + titlebarHeight };
	auto* drawList = ImGui::GetWindowDrawList();
	drawList->AddRectFilled(titlebarMin, titlebarMax, Colors::Theme::titlebar);

	drawList->AddRectFilledMultiColor(titlebarMin, ImVec2(titlebarMin.x + 380.0f, titlebarMax.y), m_TitleBarActiveColor, Colors::Theme::titlebar, Colors::Theme::titlebar, m_TitleBarActiveColor);

	// Logo
	// Hazel draws a 38x45 logo texture here. The engine cannot load textures yet,
	// so the logo is text, centred in the same spot.
	{
		const char* logoText = "MEX";
		ImFont* logoFont = ImGuiEx::Fonts::Get("Bold");
		const float logoFontSize = 20.0f;

		ImGuiEx::ScopedFont logoFontScope(logoFont);
		const ImVec2 logoTextSize = ImGui::CalcTextSize(logoText);
		const ImVec2 logoCentre = { titlebarMin.x + 14.0f + 19.0f, titlebarMin.y + 6.0f + 22.5f };
		drawList->AddText(logoFont, logoFontSize, ImVec2(logoCentre.x - logoTextSize.x * 0.5f, logoCentre.y - logoFontSize * 0.5f), Colors::Theme::textBrighter, logoText);
	}

	ImGui::BeginHorizontal("Titlebar", { ImGui::GetWindowWidth() - windowPadding.y * 2.0f, titlebarHeight });

	const float w = ImGui::GetContentRegionAvail().x;
	const float buttonsAreaWidth = 94;

	// Title bar drag area

	// The window (GLFW fork) asks through the hit test callback whether the cursor is over it
	ImGui::SetNextItemAllowOverlap();
	ImGui::InvisibleButton("##titleBarDragZone", ImVec2(w - buttonsAreaWidth, titlebarHeight), ImGuiButtonFlags_AllowOverlap);
	m_TitleBarHovered = ImGui::IsItemHovered();

	// Draw Menubar
	ImGui::SuspendLayout();
	{
		const float logoOffset = 16.0f * 2.0f + 41.0f + windowPadding.x;
		ImGui::SetCursorPos(ImVec2(logoOffset, 4.0f));
		UI_DrawMenubar();

		if (ImGui::IsItemHovered())
			m_TitleBarHovered = false;
	}

	// Project name
	{
		ImGuiEx::ScopedColour textColour(ImGuiCol_Text, Colors::Theme::textDarker);
		ImGuiEx::ScopedColour border(ImGuiCol_Border, IM_COL32(40, 40, 40, 255));

		const std::shared_ptr<Project> project = Project::GetActive();
		const std::string title = project ? project->GetConfig().Name : std::string("No Project");
		const ImVec2 textSize = ImGui::CalcTextSize(title.c_str());
		const float rightOffset = ImGui::GetWindowWidth() / 5.0f;
		ImGui::SameLine();
		ImGui::SetCursorPosX(ImGui::GetWindowWidth() - rightOffset - textSize.x);
		ImGuiEx::ShiftCursorY(1.0f + windowPadding.y);

		{
			ImGuiEx::ScopedFont boldFont(ImGuiEx::Fonts::Get("Bold"));
			ImGui::TextUnformatted(title.c_str());
		}
		if (project)
			ImGuiEx::SetTooltip("Current project (" + project->GetConfig().ProjectFileName + ")");

		ImGuiEx::DrawBorder(ImGuiEx::RectExpanded(ImGuiEx::GetItemRect(), 24.0f, 68.0f), 1.0f, 3.0f, 0.0f, -60.0f);
	}

	{
		// Centered Window title
		ImVec2 currentCursorPos = ImGui::GetCursorPos();
		const char* title = "Hazelnut";
		ImVec2 textSize = ImGui::CalcTextSize(title);
		ImGui::SetCursorPos(ImVec2(ImGui::GetWindowWidth() * 0.5f - textSize.x * 0.5f, 2.0f + windowPadding.y + 6.0f));
		ImGuiEx::ScopedFont titleBoldFont(ImGuiEx::Fonts::Get("BoldTitle"));
		ImGui::Text("%s [%s]", title, HAZELNUT_BUILD_CONFIG_NAME); // Draw title
		ImGui::SetCursorPos(currentCursorPos);
	}
	ImGui::ResumeLayout();

	// Window buttons
	// Hazel draws these with 14x14 icon textures. Until the engine can load textures
	// they are drawn as shapes: a bar, a square, two overlapping squares and a cross.
	const ImU32 buttonColN = ImGuiEx::ColourWithMultipliedValue(Colors::Theme::text, 0.9f);
	const ImU32 buttonColH = ImGuiEx::ColourWithMultipliedValue(Colors::Theme::text, 1.2f);
	const ImU32 buttonColP = Colors::Theme::textDarker;
	const float buttonWidth = 14.0f;
	const float buttonHeight = 14.0f;

	// Minimize Button

	ImGui::Spring();
	ImGuiEx::ShiftCursorY(-13.0f);
	{
		if (ImGui::InvisibleButton("Minimize", ImVec2(buttonWidth, buttonHeight)))
			m_PendingWindowAction = WindowAction::Minimize;

		const ImRect buttonRect = ImGuiEx::GetItemRect();
		const ImU32 colour = GetButtonColour(buttonColN, buttonColH, buttonColP);
		const float centreY = (buttonRect.Min.y + buttonRect.Max.y) * 0.5f;
		drawList->AddRectFilled(ImVec2(buttonRect.Min.x, centreY - 1.0f), ImVec2(buttonRect.Max.x, centreY + 1.0f), colour);
	}


	// Maximize Button

	ImGui::Spring(-1.0f, 17.0f);
	ImGuiEx::ShiftCursorY(-13.0f);
	{
		const bool isMaximized = Application::Get().GetWindow()->IsMaximized();

		if (ImGui::InvisibleButton("Maximize", ImVec2(buttonWidth, buttonHeight)))
			m_PendingWindowAction = isMaximized ? WindowAction::Restore : WindowAction::Maximize;

		const ImRect buttonRect = ImGuiEx::GetItemRect();
		const ImU32 colour = GetButtonColour(buttonColN, buttonColH, buttonColP);
		if (isMaximized)
		{
			// Restore: a square in front (bottom left) of the visible edges of a second one (top right)
			const float offset = 3.0f;
			const ImVec2 backMin = { buttonRect.Min.x + offset, buttonRect.Min.y };
			const ImVec2 backMax = { buttonRect.Max.x, buttonRect.Max.y - offset };
			drawList->AddLine(backMin, ImVec2(backMax.x, backMin.y), colour);
			drawList->AddLine(ImVec2(backMax.x, backMin.y), backMax, colour);
			drawList->AddLine(backMin, ImVec2(backMin.x, backMin.y + offset), colour);
			drawList->AddLine(ImVec2(backMax.x - offset, backMax.y), backMax, colour);

			drawList->AddRect(ImVec2(buttonRect.Min.x, buttonRect.Min.y + offset), ImVec2(buttonRect.Max.x - offset, buttonRect.Max.y), colour);
		}
		else
		{
			drawList->AddRect(buttonRect.Min, buttonRect.Max, colour);
		}
	}


	// Close Button

	ImGui::Spring(-1.0f, 15.0f);
	ImGuiEx::ShiftCursorY(-13.0f);
	{
		if (ImGui::InvisibleButton("Close", ImVec2(buttonWidth, buttonHeight)))
			Application::Get().Close();

		const ImRect buttonRect = ImGuiEx::RectExpanded(ImGuiEx::GetItemRect(), -1.0f, -1.0f);
		const ImU32 colour = GetButtonColour(Colors::Theme::text, ImGuiEx::ColourWithMultipliedValue(Colors::Theme::text, 1.4f), buttonColP);
		drawList->AddLine(buttonRect.Min, buttonRect.Max, colour, 1.5f);
		drawList->AddLine(ImVec2(buttonRect.Min.x, buttonRect.Max.y), ImVec2(buttonRect.Max.x, buttonRect.Min.y), colour, 1.5f);
	}

	ImGui::Spring(-1.0f, 18.0f);
	ImGui::EndHorizontal();

	return titlebarHeight;
}

bool EditorEngine::UI_TitleBarHitTest(int /*x*/, int /*y*/) const
{
	return m_TitleBarHovered;
}

void EditorEngine::UI_DrawProjectBrowser()
{
	// Kept in the middle of the editor window, whatever size that has
	const ImGuiViewport* viewport = ImGui::GetMainViewport();
	ImGui::SetNextWindowPos(viewport->GetCenter(), ImGuiCond_Always, ImVec2(0.5f, 0.5f));
	ImGui::SetNextWindowSize(ImVec2(720.0f, 460.0f), ImGuiCond_Always);

	// An ordinary window, not a modal popup: a modal would stop the title bar from being
	// hovered, and with it dragging the editor window and its minimize / maximize / close buttons.
	ImGuiEx::ScopedStyle windowPadding(ImGuiStyleVar_WindowPadding, ImVec2(16.0f, 16.0f));
	const ImGuiWindowFlags browserFlags = ImGuiWindowFlags_NoDocking | ImGuiWindowFlags_NoCollapse | ImGuiWindowFlags_NoSavedSettings | ImGuiWindowFlags_NoMove | ImGuiWindowFlags_NoResize;
	if (ImGui::Begin("Project Browser", nullptr, browserFlags))
	{
		ImGuiEx::Fonts::PushFont("Large");
		ImGui::TextUnformatted("Welcome to Hazelnut");
		ImGuiEx::Fonts::PopFont();

		ImGui::TextUnformatted("Create a new project or open an existing one to get started.");
		ImGui::Spacing();

		{
			ImGuiEx::ScopedStyle framePadding(ImGuiStyleVar_FramePadding, ImVec2(10, 7));
			ImGuiEx::Fonts::PushFont("Bold");

			if (ImGui::Button("New Project..."))
				UI_ShowNewProjectPopup();

			ImGui::SameLine();

			if (ImGui::Button("Open Project..."))
				OpenProject();

			ImGuiEx::Fonts::PopFont();
		}

		ImGui::Spacing();
		ImGui::Separator();
		ImGui::Spacing();

		ImGuiEx::Fonts::PushFont("Bold");
		ImGui::TextUnformatted("Recent Projects");
		ImGuiEx::Fonts::PopFont();

		if (m_UserPreferences->RecentProjects.empty())
		{
			ImGuiEx::ScopedColour textColour(ImGuiCol_Text, Colors::Theme::textDarker);
			ImGui::TextUnformatted("No recent projects.");
		}
		else
		{
			if (ImGui::BeginChild("##RecentProjects"))
			{
				const float rowHeight = ImGui::GetTextLineHeight() * 2.0f + 14.0f;

				int index = 0;
				for (const auto& [lastOpened, recentProject] : m_UserPreferences->RecentProjects)
				{
					ImGui::PushID(index++);

					// The row is one selectable, with the project's name, location and date drawn over it.
					const ImVec2 rowMin = ImGui::GetCursorScreenPos();
					const float rowWidth = ImGui::GetContentRegionAvail().x;
					if (ImGui::Selectable("##RecentProject", false, ImGuiSelectableFlags_None, ImVec2(rowWidth, rowHeight)))
					{
						// Opening is deferred to the end of the frame, so the list is not changed while it is drawn
						QueueOpenProject(std::filesystem::path(recentProject.FilePath));
					}

					ImDrawList* rowDrawList = ImGui::GetWindowDrawList();
					rowDrawList->AddText(ImVec2(rowMin.x + 8.0f, rowMin.y + 5.0f), Colors::Theme::textBrighter, recentProject.Name.c_str());
					rowDrawList->AddText(ImVec2(rowMin.x + 8.0f, rowMin.y + 7.0f + ImGui::GetTextLineHeight()), Colors::Theme::textDarker, recentProject.FilePath.c_str());

					char lastOpenedText[64] = "";
					std::tm lastOpenedTime = {};
					if (localtime_s(&lastOpenedTime, &lastOpened) == 0)
						std::strftime(lastOpenedText, sizeof(lastOpenedText), "%Y-%m-%d %H:%M", &lastOpenedTime);

					const ImVec2 lastOpenedTextSize = ImGui::CalcTextSize(lastOpenedText);
					rowDrawList->AddText(ImVec2(rowMin.x + rowWidth - lastOpenedTextSize.x - 8.0f, rowMin.y + 5.0f), Colors::Theme::textDarker, lastOpenedText);

					ImGui::PopID();
				}
			}
			ImGui::EndChild();
		}
	}
	ImGui::End();
}

void EditorEngine::UI_ShowNewProjectPopup()
{
	ImGuiEx::ShowMessageBox("New Project", [this]()
	{
		ImGuiEx::ScopedStyle padding(ImGuiStyleVar_FramePadding, ImVec2(10, 7));

		const std::string projectName = s_ProjectNameBuffer;
		const std::string projectLocation = s_NewProjectFilePathBuffer;

		ImGuiEx::Fonts::PushFont("Bold");
		std::string fullProjectPath = strlen(s_NewProjectFilePathBuffer) > 0 ? std::string(s_NewProjectFilePathBuffer) + "/" + std::string(s_ProjectNameBuffer) : "";
		ImGui::Text("Full Project Path: %s", fullProjectPath.c_str());
		ImGuiEx::Fonts::PopFont();

		ImGui::SetNextItemWidth(-1);
		ImGui::InputTextWithHint("##new_project_name", "Project Name", s_ProjectNameBuffer, MAX_PROJECT_NAME_LENGTH);

		ImVec2 label_size = ImGui::CalcTextSize("...", NULL, true);
		auto& style = ImGui::GetStyle();
		ImVec2 button_size = ImGui::CalcItemSize(ImVec2(0, 0), label_size.x + style.FramePadding.x * 2.0f, label_size.y + style.FramePadding.y * 2.0f);

		ImGui::SetNextItemWidth(590 - button_size.x - style.FramePadding.x * 2.0f - style.ItemInnerSpacing.x - 1);
		ImGui::InputTextWithHint("##new_project_location", "Project Location", s_NewProjectFilePathBuffer, MAX_PROJECT_FILEPATH_LENGTH);

		ImGui::SameLine();

		if (ImGui::Button("..."))
		{
			const std::filesystem::path result = FileSystem::OpenFolderDialog();
			if (!result.empty())
				snprintf(s_NewProjectFilePathBuffer, MAX_PROJECT_FILEPATH_LENGTH, "%s", PathToUtf8(result).c_str());
		}

		// Nothing is created until the name and the location are usable
		const char* problem = GetNewProjectProblem(projectName, projectLocation);
		if (problem)
		{
			ImGuiEx::ScopedColour textColour(ImGuiCol_Text, Colors::Theme::textDarker);
			ImGui::TextUnformatted(problem);
		}

		ImGui::Separator();

		ImGuiEx::Fonts::PushFont("Bold");
		{
			ImGuiEx::ScopedDisable disable(problem != nullptr);
			if (ImGui::Button("Create"))
			{
				CreateProject(PathFromUtf8(fullProjectPath), projectName);
				ImGui::CloseCurrentPopup();
			}
		}

		ImGui::SameLine();

		if (ImGui::Button("Cancel"))
		{
			memset(s_ProjectNameBuffer, 0, MAX_PROJECT_NAME_LENGTH);
			memset(s_NewProjectFilePathBuffer, 0, MAX_PROJECT_FILEPATH_LENGTH);
			ImGui::CloseCurrentPopup();
		}
		ImGuiEx::Fonts::PopFont();
	}, 600);
}

void EditorEngine::CreateProject(std::filesystem::path projectPath, const std::string& projectName)
{
	// Every step can fail (no permission, disk full, missing template): report it instead of throwing
	std::error_code errorCode;

	if (!std::filesystem::exists(projectPath, errorCode))
		std::filesystem::create_directories(projectPath, errorCode);

	if (errorCode)
	{
		ImGuiEx::ShowSimpleMessageBox("Create Project Failed", std::format("Could not create the project folder:\n{}\n\n{}", PathToUtf8(projectPath), errorCode.message()));
		return;
	}

	// The template is found relative to the working directory, like the rest of the editor's resources
	std::filesystem::copy("Resources/NewProjectTemplate", projectPath, std::filesystem::copy_options::recursive, errorCode);
	if (errorCode)
	{
		ImGuiEx::ShowSimpleMessageBox("Create Project Failed", std::format("Could not copy the project template (Resources/NewProjectTemplate) from the working directory:\n{}\n\n{}", PathToUtf8(std::filesystem::current_path(errorCode)), errorCode.message()));
		return;
	}

	const std::filesystem::path projectFilePath = projectPath / PathFromUtf8(projectName + ".mproj");

	{
		// Project File
		std::ifstream stream(projectPath / "Project.mproj");
		if (!stream.is_open())
		{
			ImGuiEx::ShowSimpleMessageBox("Create Project Failed", "The project template has no Project.mproj.");
			return;
		}

		std::stringstream ss;
		ss << stream.rdbuf();
		stream.close();

		std::string str = ss.str();
		ReplaceToken(str, "$PROJECT_NAME$", projectName);

		std::ofstream ostream(projectPath / "Project.mproj");
		ostream << str;
		ostream.close();

		std::filesystem::rename(projectPath / "Project.mproj", projectFilePath, errorCode);
		if (errorCode)
		{
			ImGuiEx::ShowSimpleMessageBox("Create Project Failed", std::format("Could not create the project file:\n{}\n\n{}", PathToUtf8(projectFilePath), errorCode.message()));
			return;
		}
	}

	OpenProject(projectFilePath);

	const std::shared_ptr<Project> project = Project::GetActive();
	if (!project)
		return;

	// The folder the project keeps its assets in ("Content")
	std::filesystem::create_directories(project->GetAssetDirectory(), errorCode);

	SaveProject();
}

void EditorEngine::OpenProject()
{
	std::filesystem::path filepath = FileSystem::OpenFileDialog({ { "Mortar Project", "mproj" } });

	if (filepath.empty())
		return;

	// stash the filepath away.  Actual opening of project is deferred until it is "safe" to do so.
	QueueOpenProject(filepath);
}

void EditorEngine::QueueOpenProject(const std::filesystem::path& filepath)
{
	snprintf(s_OpenProjectFilePathBuffer, MAX_PROJECT_FILEPATH_LENGTH, "%s", PathToUtf8(filepath).c_str());
}

void EditorEngine::OpenProject(const std::filesystem::path& filepath)
{
	memset(s_OpenProjectFilePathBuffer, 0, MAX_PROJECT_FILEPATH_LENGTH);

	std::error_code errorCode;
	if (!std::filesystem::exists(filepath, errorCode))
	{
		std::print("[Editor] Tried to open a project that doesn't exist. Project path: {}\n", PathToUtf8(filepath));
		ImGuiEx::ShowSimpleMessageBox("Open Project Failed", std::format("The project file does not exist:\n{}", PathToUtf8(filepath)));
		return;
	}

	// Load first: when the file cannot be read, the project that is open stays open
	std::shared_ptr<Project> project = std::make_shared<Project>();
	ProjectSerializer serializer(project);
	if (!serializer.Deserialize(filepath))
	{
		std::print("[Editor] Failed to load project file: {}\n", PathToUtf8(filepath));
		ImGuiEx::ShowSimpleMessageBox("Open Project Failed", std::format("The file is not a valid project file:\n{}", PathToUtf8(filepath)));
		return;
	}

	if (Project::GetActive())
		CloseProject();

	Project::SetActive(project);

	m_ProjectSettingsWindow.OnProjectChanged(project);

	memset(s_ProjectNameBuffer, 0, MAX_PROJECT_NAME_LENGTH);
	memset(s_NewProjectFilePathBuffer, 0, MAX_PROJECT_FILEPATH_LENGTH);

	AddRecentProject(project->GetConfig().Name, std::filesystem::path(project->GetConfig().ProjectDirectory) / project->GetConfig().ProjectFileName);
	UpdateWindowTitle();

	std::print("[Editor] Opened project '{}' ({})\n", project->GetConfig().Name, PathToUtf8(filepath));
}

void EditorEngine::AddRecentProject(const std::string& name, const std::filesystem::path& filepath)
{
	auto& recentProjects = m_UserPreferences->RecentProjects;

	// One entry per project file
	for (auto it = recentProjects.begin(); it != recentProjects.end(); )
	{
		std::error_code errorCode;
		const std::filesystem::path recentFilePath = it->second.FilePath;
		if (recentFilePath == filepath || std::filesystem::equivalent(recentFilePath, filepath, errorCode))
			it = recentProjects.erase(it);
		else
			it++;
	}

	RecentProject projectEntry;
	projectEntry.Name = name;
	projectEntry.FilePath = filepath.string();
	projectEntry.LastOpened = time(NULL);

	// The list is keyed by time: two projects opened in the same second must not overwrite each other
	while (recentProjects.find(projectEntry.LastOpened) != recentProjects.end())
		projectEntry.LastOpened++;

	recentProjects[projectEntry.LastOpened] = projectEntry;

	UserPreferencesSerializer preferencesSerializer(m_UserPreferences);
	preferencesSerializer.Serialize(m_UserPreferences->FilePath);
}

void EditorEngine::SaveProject()
{
	const std::shared_ptr<Project> project = Project::GetActive();
	if (!project)
		return;

	ProjectWriter writer(project);
	writer.Write(std::filesystem::path(project->GetConfig().ProjectDirectory) / project->GetConfig().ProjectFileName);
}

void EditorEngine::CloseProject(bool unloadProject)
{
	if (!Project::GetActive())
		return;

	SaveProject();

	m_ProjectSettingsWindow.OnProjectChanged(nullptr);
	m_ShowProjectSettings = false;

	if (unloadProject)
		Project::SetActive(nullptr);

	UpdateWindowTitle();
}

void EditorEngine::OnImGuiRender()
{
	// ImGui + Dockspace Setup ------------------------------------------------------------------------------
	ImGuiIO& io = ImGui::GetIO();
	ImGuiStyle& style = ImGui::GetStyle();

	io.ConfigWindowsResizeFromEdges = io.BackendFlags & ImGuiBackendFlags_HasMouseCursors;

	// We are using the ImGuiWindowFlags_NoDocking flag to make the parent window not dockable into,
	// because it would be confusing to have two docking targets within each others.
	ImGuiWindowFlags window_flags = ImGuiWindowFlags_NoDocking;

	ImGuiViewport* viewport = ImGui::GetMainViewport();
	ImGui::SetNextWindowPos(viewport->Pos);
	ImGui::SetNextWindowSize(viewport->Size);
	ImGui::SetNextWindowViewport(viewport->ID);
	ImGui::PushStyleVar(ImGuiStyleVar_WindowRounding, 0.0f);
	ImGui::PushStyleVar(ImGuiStyleVar_WindowBorderSize, 0.0f);
	window_flags |= ImGuiWindowFlags_NoTitleBar | ImGuiWindowFlags_NoCollapse | ImGuiWindowFlags_NoResize | ImGuiWindowFlags_NoMove;
	window_flags |= ImGuiWindowFlags_NoBringToFrontOnFocus | ImGuiWindowFlags_NoNavFocus;

	const bool isMaximized = Application::Get().GetWindow()->IsMaximized();

	ImGui::PushStyleVar(ImGuiStyleVar_WindowPadding, isMaximized ? ImVec2(6.0f, 6.0f) : ImVec2(1.0f, 1.0f));
	ImGui::PushStyleVar(ImGuiStyleVar_WindowBorderSize, 3.0f);

	ImGui::PushStyleColor(ImGuiCol_MenuBarBg, ImVec4{ 0.0f, 0.0f, 0.0f, 0.0f });
	ImGui::Begin("DockSpace Demo", nullptr, window_flags);
	ImGui::PopStyleColor(); // MenuBarBg
	ImGui::PopStyleVar(2);

	ImGui::PopStyleVar(2);

	{
		ImGuiEx::ScopedColour windowBorder(ImGuiCol_Border, IM_COL32(50, 50, 50, 255));
		// Draw window border if the window is not maximized
		if (!isMaximized)
			ImGuiEx::RenderWindowOuterBorders(ImGui::GetCurrentWindow());
	}

	const float titlebarHeight = UI_DrawTitlebar();
	ImGui::SetCursorPosY(titlebarHeight + ImGui::GetCurrentWindow()->WindowPadding.y);

	// Dockspace
	float minWinSizeX = style.WindowMinSize.x;
	style.WindowMinSize.x = 370.0f;
	ImGui::DockSpace(ImGui::GetID("MyDockspace"));
	style.WindowMinSize.x = minWinSizeX;

	ImGui::End();

	// Editor Panel ------------------------------------------------------------------------------
	if (Project::GetActive())
	{
		if (m_ShowProjectSettings)
			m_ProjectSettingsWindow.OnImGuiRender(m_ShowProjectSettings);
	}
	else
	{
		UI_DrawProjectBrowser();
	}

	// Ctrl+O, unless a popup is open or a text field has the keyboard
	if (ImGui::IsKeyChordPressed(ImGuiMod_Ctrl | ImGuiKey_O) && !io.WantTextInput && !ImGui::IsPopupOpen(nullptr, ImGuiPopupFlags_AnyPopupId))
		OpenProject();

	ImGuiEx::RenderMessageBoxes();

	if (strlen(s_OpenProjectFilePathBuffer) > 0)
		OpenProject(PathFromUtf8(s_OpenProjectFilePathBuffer));
}
