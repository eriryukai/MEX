// Copyright (c) CreationArt. All Rights Reserved.

#pragma once

#include "WindowTypes.h"

#include <functional>
#include <string>

class Window
{
public:
	Window();
	~Window();

	bool Create(const WindowSpecification& Spec);
	void Destroy();

	void PumpMessages();
	bool ShouldClose() const;

	void PollFramebufferSize(uint32_t& OutWidth, uint32_t& OutHeight) const;
	void WaitEventsTimeout(double Seconds) const;

	void* GetNativeHandle() const;

	// Backend specific render target handle, i.e. an HWND on Windows. This is what the
	// renderer needs in order to create a swap chain, as opposed to GetNativeHandle()
	// which returns the backend's own window object.
	void* GetHandle() const;

	uint32_t GetWidth() const;
	uint32_t GetHeight() const;

	void SetTitle(const std::string& InTitle);

	void Maximize();
	void Restore();
	void Minimize();
	bool IsMaximized() const;

	// For a window created without decoration (WindowSpecification::SetDecorated(false)) the
	// application draws the title bar itself. The callback tells the OS whether a point of the
	// window (in window coordinates) is on that title bar, i.e. whether it drags the window.
	void SetTitlebarHitTestCallback(std::function<bool(int X, int Y)> InCallback);

private:
	void* m_NativeHandle = nullptr;
	bool m_bShouldClose = false;
	WindowSpecification m_Spec;
};
