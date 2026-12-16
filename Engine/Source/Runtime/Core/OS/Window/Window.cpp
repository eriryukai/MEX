// Copyright (c) CreationArt. All Rights Reserved.

#include "Window.h"

#if MORTAR_PLATFORM_WINDOWS
#include "Platform/GLFWWindow.h"
#else
#error "No window backend defined."
#endif

Window::Window() = default;

Window::~Window()
{
	Destroy();
}

bool Window::Create(const WindowSpecification& Spec)
{
	m_Spec = Spec;

#if MORTAR_PLATFORM_WINDOWS
	m_NativeHandle = GLFWWindow::Create(Spec);
	return m_NativeHandle != nullptr;
#else
	return false;
#endif
}

void Window::Destroy()
{
	if (!m_NativeHandle)
	{
		return;
	}

#if MORTAR_PLATFORM_WINDOWS
	GLFWWindow::Destroy(m_NativeHandle);
#endif
	m_NativeHandle = nullptr;
}

void Window::PumpMessages()
{
	if (!m_NativeHandle)
	{
		return;
	}

#if MORTAR_PLATFORM_WINDOWS
	GLFWWindow::PumpMessages(m_bShouldClose);
#endif
}

bool Window::ShouldClose() const
{
	return m_bShouldClose;
}

void Window::PollFramebufferSize(uint32_t& OutWidth, uint32_t& OutHeight) const
{
#if MORTAR_PLATFORM_WINDOWS
	GLFWWindow::PollFramebufferSize(m_NativeHandle, OutWidth, OutHeight);
#endif
}

void Window::WaitEventsTimeout(double Seconds) const
{
#if MORTAR_PLATFORM_WINDOWS
	GLFWWindow::WaitEventsTimeout(Seconds);
#endif
}

void* Window::GetNativeHandle() const
{
	return m_NativeHandle;
}

void* Window::GetHandle() const
{
#if MORTAR_PLATFORM_WINDOWS
	return GLFWWindow::GetRenderHandle(m_NativeHandle);
#endif
}

uint32_t Window::GetWidth() const
{
	return m_Spec.GetWidth();
}

uint32_t Window::GetHeight() const
{
	return m_Spec.GetHeight();
}

void Window::SetTitle(const std::string& InTitle)
{
	m_Spec.SetTitle(InTitle);

#if MORTAR_PLATFORM_WINDOWS
	GLFWWindow::SetTitle(m_NativeHandle, InTitle);
#endif
}

void Window::Maximize()
{
#if MORTAR_PLATFORM_WINDOWS
	GLFWWindow::Maximize(m_NativeHandle);
#endif
}

void Window::Restore()
{
#if MORTAR_PLATFORM_WINDOWS
	GLFWWindow::Restore(m_NativeHandle);
#endif
}

void Window::Minimize()
{
#if MORTAR_PLATFORM_WINDOWS
	GLFWWindow::Minimize(m_NativeHandle);
#endif
}

bool Window::IsMaximized() const
{
#if MORTAR_PLATFORM_WINDOWS
	return GLFWWindow::IsMaximized(m_NativeHandle);
#else
	return false;
#endif
}

void Window::SetTitlebarHitTestCallback(std::function<bool(int X, int Y)> InCallback)
{
#if MORTAR_PLATFORM_WINDOWS
	GLFWWindow::SetTitlebarHitTestCallback(std::move(InCallback));
#endif
}
