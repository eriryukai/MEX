#pragma once

#include "Build/BuildMode.h"
#include "ImGui/Colors.h"
#include "ImGui/ImGuiFonts.h"
#include "ImGui/ImGuiUtilities.h"

#include <cstdint>
#include <functional>
#include <string>

EDITOR_ONLY_HEADER();

// The subset of Hazel's ImGuiEx (Hazel/ImGui/ImGuiEx.h, ImGuiCore.h) that the editor uses:
// modal message boxes and the two-column property grid.
namespace ImGuiEx {

	//=========================================================================================
	/// Message boxes

#define HZ_MESSAGE_BOX_OK_BUTTON (1u << 0)
#define HZ_MESSAGE_BOX_CANCEL_BUTTON (1u << 1)
#define HZ_MESSAGE_BOX_USER_FUNC (1u << 2)
#define HZ_MESSAGE_BOX_AUTO_SIZE (1u << 3)

	// Queues a modal popup showing a text and the requested buttons.
	void ShowSimpleMessageBox(const char* title, const std::string& message, uint32_t flags = HZ_MESSAGE_BOX_OK_BUTTON);

	// Queues a modal popup whose content is drawn by renderFunction.
	void ShowMessageBox(const char* title, const std::function<void()>& renderFunction, uint32_t width = 600, uint32_t height = 0, uint32_t minWidth = 0, uint32_t minHeight = 0, uint32_t maxWidth = UINT32_MAX, uint32_t maxHeight = UINT32_MAX, uint32_t flags = HZ_MESSAGE_BOX_AUTO_SIZE);

	// Opens and draws the queued message boxes. Call once per frame, outside any other window.
	void RenderMessageBoxes();

	//=========================================================================================
	/// Property grid

	const char* GenerateID();
	void PushID();
	void PopID();

	bool PropertyGridHeader(const std::string& name, bool openByDefault = true);

	void BeginPropertyGrid(uint32_t columns = 2);
	void EndPropertyGrid();

	bool Property(const char* label, std::string& value);
	bool Property(const char* label, bool& value);
	bool PropertySlider(const char* label, int& value, int min, int max);

} // namespace ImGuiEx
