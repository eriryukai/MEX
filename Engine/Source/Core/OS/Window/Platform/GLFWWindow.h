// Copyright (c) CreationArt. All Rights Reserved.

#pragma once

#include "OS/Window/WindowTypes.h"

#include <functional>
#include <string>

namespace GLFWWindow
{
	void* Create(const WindowSpecification& Spec);
	void Destroy(void* WindowHandle);
	void PumpMessages(bool& bOutShouldClose);
	void PollFramebufferSize(void* WindowHandle, uint32_t& OutWidth, uint32_t& OutHeight);
	void WaitEventsTimeout(double Seconds);
	void* GetRenderHandle(void* WindowHandle);

	void SetTitle(void* WindowHandle, const std::string& Title);
	void Maximize(void* WindowHandle);
	void Restore(void* WindowHandle);
	void Minimize(void* WindowHandle);
	bool IsMaximized(void* WindowHandle);
	void SetTitlebarHitTestCallback(std::function<bool(int X, int Y)> Callback);
}
