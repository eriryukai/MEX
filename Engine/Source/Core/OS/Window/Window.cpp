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
