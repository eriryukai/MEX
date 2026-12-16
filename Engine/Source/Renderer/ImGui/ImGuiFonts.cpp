#include "ImGui/ImGuiFonts.h"

#include <filesystem>
#include <print>
#include <unordered_map>

namespace ImGuiEx {

	static std::unordered_map<std::string, ImFont*> s_Fonts;

	bool Fonts::Add(const FontConfiguration& config, bool isDefault)
	{
		if (s_Fonts.find(config.FontName) != s_Fonts.end())
		{
			std::print("[ImGui] Tried to add font with name '{}' but that name is already taken!\n", config.FontName);
			return false;
		}

		// Font files are optional: without them the UI falls back to the built-in ImGui font.
		const std::string filePath(config.FilePath);
		if (!std::filesystem::exists(filePath))
		{
			std::print("[ImGui] Font file '{}' not found (working directory: '{}').\n", filePath, std::filesystem::current_path().string());
			return false;
		}

		ImFontConfig imguiFontConfig;
		imguiFontConfig.MergeMode = config.MergeWithLast;
		ImGuiIO& io = ImGui::GetIO();
		ImFont* font = io.Fonts->AddFontFromFileTTF(filePath.c_str(), config.Size, &imguiFontConfig, config.GlyphRanges == nullptr ? io.Fonts->GetGlyphRangesDefault() : config.GlyphRanges);
		if (!font)
		{
			std::print("[ImGui] Failed to load font file '{}'.\n", filePath);
			return false;
		}

		s_Fonts[config.FontName] = font;

		if (isDefault)
			io.FontDefault = font;

		return true;
	}

	ImFont* Fonts::Get(const std::string& fontName)
	{
		if (s_Fonts.find(fontName) == s_Fonts.end())
			return ImGui::GetIO().FontDefault;

		return s_Fonts.at(fontName);
	}

	void Fonts::PushFont(const std::string& fontName)
	{
		// A null font keeps the current one, so this is safe when no font was registered at all.
		ImFont* font = Get(fontName);
		ImGui::PushFont(font, font ? font->LegacySize : 0.0f);
	}

	void Fonts::PopFont()
	{
		ImGui::PopFont();
	}

}
