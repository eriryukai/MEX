#pragma once

// imgui_internal.h requires this to be defined before imgui.h is first included.
#ifndef IMGUI_DEFINE_MATH_OPERATORS
#define IMGUI_DEFINE_MATH_OPERATORS
#endif
#include "imgui.h"

#include <string>
#include <string_view>

// Named fonts, taken from Hazel (Hazel/ImGui/ImGuiFonts.h).
namespace ImGuiEx {

	struct FontConfiguration
	{
		std::string FontName;
		std::string_view FilePath;
		float Size = 16.0f;
		const ImWchar* GlyphRanges = nullptr;
		bool MergeWithLast = false;
	};

	class Fonts
	{
	public:
		// Returns false, and registers nothing, when the font file cannot be loaded.
		static bool Add(const FontConfiguration& config, bool isDefault = false);
		static void PushFont(const std::string& fontName);
		static void PopFont();
		// The default font when there is no font with that name.
		static ImFont* Get(const std::string& fontName);
	};

}
