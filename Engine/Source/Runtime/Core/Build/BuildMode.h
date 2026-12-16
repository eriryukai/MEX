// Copyright CreationArtStudios and eriryukhai. All Rights Reserved.

#pragma once

#include <cstdint>

/*
 * The SKU this binary was built as. It is decided when the project files are generated and fixed at compile time.
 *
 *   EngineMode (the Game SKU)   : the game. No editor code, runs cooked data.
 *   ToolMode   (the Editor SKU) : the editor. The editor code is compiled in, runs uncooked data.
 *
 * Engine\Build\Target\EngineTarget.sharpmake.cs makes one configuration per SKU ("Debug", "Debug Editor", ...) and
 * Engine.sharpmake.cs turns the SKU into the define MORTAR_WITH_EDITOR: 1 for ToolMode, 0 for EngineMode. It is
 * always defined, so a build that lost it stops here instead of quietly becoming EngineMode.
 *
 * The SKU is not "the editor is running the game". Play in editor is something ToolMode does at runtime, it is
 * not a third SKU.
 *
 * The two paths are two source trees:
 *
 *   Engine\Source\Runtime : built by both SKUs. It never includes anything from Source\Editor.
 *   Engine\Source\Editor  : built by ToolMode only. It uses Source\Runtime. Each of its headers starts with
 *                           EDITOR_ONLY_HEADER(), so a Runtime file that reaches for one fails to compile in EngineMode.
 *
 * A Runtime file sometimes has to know the mode. Keep it small, and pick the form by what the code needs:
 *
 *   Code that exists in both modes and only behaves differently: if constexpr (IsToolMode()), or a value
 *   (IsEngineMode()). Both branches still have to compile, so they cannot name an editor type.
 *
 *   Code that names an editor type: it belongs in Source\Editor. When splitting it out costs more than it is worth,
 *   #if MORTAR_WITH_EDITOR ... #endif, or IF_EDITOR(...) for a statement or two.
 */

#ifndef MORTAR_WITH_EDITOR
	#error "MORTAR_WITH_EDITOR is not defined. The build defines it as 1 (ToolMode) or 0 (EngineMode), see Engine.sharpmake.cs."
#endif

enum class EBuildMode : uint8_t
{
	Engine,
	Tool,
};

#if MORTAR_WITH_EDITOR
	inline constexpr EBuildMode GBuildMode = EBuildMode::Tool;

	// The code is there in ToolMode and gone in EngineMode.
	#define IF_EDITOR(...) __VA_ARGS__
#else
	inline constexpr EBuildMode GBuildMode = EBuildMode::Engine;

	#define IF_EDITOR(...)
#endif

constexpr bool IsToolMode()
{
	return GBuildMode == EBuildMode::Tool;
}

constexpr bool IsEngineMode()
{
	return GBuildMode == EBuildMode::Engine;
}

constexpr const char* GetBuildModeName()
{
	return IsToolMode() ? "ToolMode" : "EngineMode";
}

// After the includes of every header under Source\Editor: the editor path is not for EngineMode.
#define EDITOR_ONLY_HEADER() static_assert(IsToolMode(), "Editor path: this header is ToolMode only, EngineMode must not include it.")
