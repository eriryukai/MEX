#include "ImGui/ImGuiEx.h"

#include <algorithm>
#include <cassert>
#include <cctype>
#include <cstdio>
#include <format>
#include <map>

namespace ImGuiEx {

	//=========================================================================================
	/// Message boxes

	struct MessageBoxData
	{
		std::string Title = "";
		std::string Body = "";
		uint32_t Flags = 0;
		uint32_t Width = 0;
		uint32_t Height = 0;
		uint32_t MinWidth = 0;
		uint32_t MinHeight = 0;
		uint32_t MaxWidth = UINT32_MAX;
		uint32_t MaxHeight = UINT32_MAX;
		std::function<void()> UserRenderFunction;
		bool ShouldOpen = true;
		bool IsOpen = false;
	};

	// One registry for the whole program. A std::map keeps its iterators valid on insertion,
	// so a render function may queue another message box while the boxes are being drawn.
	static std::map<std::string, MessageBoxData> s_MessageBoxes;

	void ShowSimpleMessageBox(const char* title, const std::string& message, uint32_t flags)
	{
		auto& messageBoxData = s_MessageBoxes[title];
		messageBoxData.Title = std::format("{0}##MessageBox{1}", title, s_MessageBoxes.size() + 1);
		messageBoxData.Body = message;
		messageBoxData.UserRenderFunction = nullptr;
		messageBoxData.Flags = flags;
		messageBoxData.Width = 600;
		messageBoxData.Height = 0;
		messageBoxData.ShouldOpen = true;
	}

	void ShowMessageBox(const char* title, const std::function<void()>& renderFunction, uint32_t width, uint32_t height, uint32_t minWidth, uint32_t minHeight, uint32_t maxWidth, uint32_t maxHeight, uint32_t flags)
	{
		auto& messageBoxData = s_MessageBoxes[title];
		messageBoxData.Title = std::format("{0}##MessageBox{1}", title, s_MessageBoxes.size() + 1);
		messageBoxData.UserRenderFunction = renderFunction;
		messageBoxData.Flags = HZ_MESSAGE_BOX_USER_FUNC | flags;
		messageBoxData.Width = width;
		messageBoxData.Height = height;
		messageBoxData.MinWidth = minWidth;
		messageBoxData.MinHeight = minHeight;
		messageBoxData.MaxWidth = maxWidth;
		messageBoxData.MaxHeight = maxHeight;
		messageBoxData.ShouldOpen = true;
	}

	void RenderMessageBoxes()
	{
		for (auto& [key, messageBoxData] : s_MessageBoxes)
		{
			if (messageBoxData.ShouldOpen && !ImGui::IsPopupOpen(nullptr, ImGuiPopupFlags_AnyPopupId))
			{
				ImGui::OpenPopup(messageBoxData.Title.c_str());
				messageBoxData.ShouldOpen = false;
				messageBoxData.IsOpen = true;
			}

			if (!messageBoxData.IsOpen)
				continue;

			if (!ImGui::IsPopupOpen(messageBoxData.Title.c_str()))
			{
				messageBoxData.IsOpen = false;
				continue;
			}

			if (messageBoxData.Width != 0 || messageBoxData.Height != 0)
			{
				ImVec2 center = ImGui::GetMainViewport()->GetCenter();
				ImGui::SetNextWindowPos(center, ImGuiCond_Appearing, ImVec2(0.5f, 0.5f));
				ImGui::SetNextWindowSize(ImVec2{ (float)messageBoxData.Width, (float)messageBoxData.Height }, ImGuiCond_Appearing);
			}

			ImGuiWindowFlags windowFlags = 0;
			if (messageBoxData.Flags & HZ_MESSAGE_BOX_AUTO_SIZE)
			{
				windowFlags |= ImGuiWindowFlags_AlwaysAutoResize;
			}
			else
			{
				ImGui::SetNextWindowSizeConstraints(ImVec2{ (float)messageBoxData.MinWidth, (float)messageBoxData.MinHeight }, ImVec2{ (float)messageBoxData.MaxWidth, (float)messageBoxData.MaxHeight });
			}

			if (ImGui::BeginPopupModal(messageBoxData.Title.c_str(), &messageBoxData.IsOpen, windowFlags))
			{
				if (messageBoxData.Flags & HZ_MESSAGE_BOX_USER_FUNC)
				{
					assert(messageBoxData.UserRenderFunction && "No render function provided for message box!");
					messageBoxData.UserRenderFunction();
				}
				else
				{
					ImGui::TextWrapped("%s", messageBoxData.Body.c_str());

					if (messageBoxData.Flags & HZ_MESSAGE_BOX_OK_BUTTON)
					{
						if (ImGui::Button("Ok"))
							ImGui::CloseCurrentPopup();

						if (messageBoxData.Flags & HZ_MESSAGE_BOX_CANCEL_BUTTON)
							ImGui::SameLine();
					}

					if (messageBoxData.Flags & HZ_MESSAGE_BOX_CANCEL_BUTTON && ImGui::Button("Cancel"))
					{
						ImGui::CloseCurrentPopup();
					}
				}

				ImGui::EndPopup();
			}
		}
	}

	//=========================================================================================
	/// Property grid

	static int s_UIContextID = 0;
	static uint32_t s_Counter = 0;
	static char s_IDBuffer[16 + 2 + 1] = "##";

	const char* GenerateID()
	{
		snprintf(s_IDBuffer + 2, 16, "%u", s_Counter++);
		return s_IDBuffer;
	}

	void PushID()
	{
		ImGui::PushID(s_UIContextID++);
		s_Counter = 0;
	}

	void PopID()
	{
		ImGui::PopID();
		s_UIContextID--;
	}

	bool PropertyGridHeader(const std::string& name, bool openByDefault)
	{
		ImGuiTreeNodeFlags treeNodeFlags = ImGuiTreeNodeFlags_Framed
			| ImGuiTreeNodeFlags_SpanAvailWidth
			| ImGuiTreeNodeFlags_AllowOverlap
			| ImGuiTreeNodeFlags_FramePadding;

		if (openByDefault)
			treeNodeFlags |= ImGuiTreeNodeFlags_DefaultOpen;

		bool open = false;
		const float framePaddingX = 6.0f;
		const float framePaddingY = 6.0f; // affects height of the header

		ImGuiEx::ScopedStyle headerRounding(ImGuiStyleVar_FrameRounding, 0.0f);
		ImGuiEx::ScopedStyle headerPaddingAndHeight(ImGuiStyleVar_FramePadding, ImVec2{ framePaddingX, framePaddingY });

		std::string upperCaseName = name;
		std::transform(upperCaseName.begin(), upperCaseName.end(), upperCaseName.begin(), [](unsigned char character) { return static_cast<char>(std::toupper(character)); });

		ImGui::PushID(name.c_str());
		open = ImGui::TreeNodeEx("##dummy_id", treeNodeFlags, "%s", upperCaseName.c_str());
		ImGui::PopID();

		return open;
	}

	void BeginPropertyGrid(uint32_t columns)
	{
		PushID();
		ImGui::PushStyleVar(ImGuiStyleVar_ItemSpacing, ImVec2(8.0f, 8.0f));
		ImGui::PushStyleVar(ImGuiStyleVar_FramePadding, ImVec2(4.0f, 4.0f));
		ImGui::Columns(columns);
	}

	void EndPropertyGrid()
	{
		ImGui::Columns(1);
		Draw::Underline();
		ImGui::PopStyleVar(2); // ItemSpacing, FramePadding
		ShiftCursorY(18.0f);
		ImGui::Dummy({ 0.0f,0.0f }); // From ImGui 1.89, extending content size via SetCursorPos (which ShiftCursorY() calls), requires submission of an item. Refer ImGui::ErrorCheckUsingSetCursorPosToExtendParentBoundaries()

		PopID();
	}

	bool Property(const char* label, std::string& value)
	{
		bool modified = false;

		ShiftCursor(10.0f, 9.0f);
		ImGui::TextUnformatted(label);

		ImGui::NextColumn();
		ShiftCursorY(4.0f);
		ImGui::PushItemWidth(-1);

		modified = ImGuiEx::InputText(std::format("##{0}", label).c_str(), &value);

		ImGui::PopItemWidth();
		ImGui::NextColumn();
		Draw::Underline();

		return modified;
	}

	bool Property(const char* label, bool& value)
	{
		bool modified = false;

		ShiftCursor(10.0f, 9.0f);
		ImGui::TextUnformatted(label);

		ImGui::NextColumn();
		ShiftCursorY(4.0f);
		ImGui::PushItemWidth(-1);

		modified = ImGuiEx::Checkbox(std::format("##{0}", label).c_str(), &value);

		ImGui::PopItemWidth();
		ImGui::NextColumn();
		Draw::Underline();

		return modified;
	}

	bool PropertySlider(const char* label, int& value, int min, int max)
	{
		ShiftCursor(10.0f, 9.0f);
		ImGui::TextUnformatted(label);

		ImGui::NextColumn();
		ShiftCursorY(4.0f);
		ImGui::PushItemWidth(-1);

		bool modified = ImGuiEx::SliderInt32(GenerateID(), &value, min, max);

		ImGui::PopItemWidth();
		ImGui::NextColumn();
		Draw::Underline();

		return modified;
	}

} // namespace ImGuiEx
