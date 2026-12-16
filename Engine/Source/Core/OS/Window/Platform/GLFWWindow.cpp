// Copyright (c) CreationArt. All Rights Reserved.

#include "GLFWWindow.h"

#define GLFW_INCLUDE_NONE
#include <GLFW/glfw3.h>
#define GLFW_EXPOSE_NATIVE_WIN32
#include <GLFW/glfw3native.h>

static GLFWwindow* s_Window = nullptr;
static std::function<bool(int X, int Y)> s_TitlebarHitTestCallback;

void* GLFWWindow::Create(const WindowSpecification& Spec)
{
	if (!glfwInit())
	{
		return nullptr;
	}

	glfwWindowHint(GLFW_CLIENT_API, GLFW_NO_API);
	glfwWindowHint(GLFW_TITLEBAR, Spec.GetDecorated() ? GLFW_TRUE : GLFW_FALSE);
	glfwWindowHint(GLFW_RESIZABLE, Spec.GetResizable() ? GLFW_TRUE : GLFW_FALSE);

	GLFWmonitor* Monitor = Spec.GetFullscreen() ? glfwGetPrimaryMonitor() : nullptr;

	glfwWindowHint(GLFW_VISIBLE, GLFW_FALSE);

	s_Window = glfwCreateWindow(
		static_cast<int>(Spec.GetWidth()),
		static_cast<int>(Spec.GetHeight()),
		Spec.GetTitle().c_str(),
		Monitor,
		nullptr
	);

	if (!s_Window)
	{
		glfwTerminate();
		return nullptr;
	}

	glfwSetTitlebarHitTestCallback(s_Window, [](GLFWwindow* /*Window*/, int X, int Y, int* OutHit)
	{
		*OutHit = (s_TitlebarHitTestCallback && s_TitlebarHitTestCallback(X, Y)) ? 1 : 0;
	});

	// Spec.IconPath is plumbed through but not applied yet: the project has no image
	// decoder, so there is nothing that could turn the file into a GLFWimage here.

	if (!Spec.GetFullscreen())
	{
		if (!Spec.GetStartMaximized())
		{
			if (const GLFWvidmode* VideoMode = glfwGetVideoMode(glfwGetPrimaryMonitor()))
			{
				// Centered on the primary monitor
				int WindowWidth = 0, WindowHeight = 0;
				glfwGetWindowSize(s_Window, &WindowWidth, &WindowHeight);
				glfwSetWindowPos(s_Window, (VideoMode->width - WindowWidth) / 2, (VideoMode->height - WindowHeight) / 2);
			}
		}

		glfwShowWindow(s_Window);

		if (Spec.GetStartMaximized())
		{
			glfwMaximizeWindow(s_Window);
		}
	}

	return static_cast<void*>(s_Window);
}

void GLFWWindow::Destroy(void* WindowHandle)
{
	if (WindowHandle)
	{
		glfwDestroyWindow(static_cast<GLFWwindow*>(WindowHandle));
	}
	glfwTerminate();
	s_Window = nullptr;
	s_TitlebarHitTestCallback = nullptr;
}

void GLFWWindow::PumpMessages(bool& bOutShouldClose)
{
	glfwPollEvents();

	if (s_Window && glfwWindowShouldClose(s_Window))
	{
		bOutShouldClose = true;
	}
}

void GLFWWindow::PollFramebufferSize(void* WindowHandle, uint32_t& OutWidth, uint32_t& OutHeight)
{
	OutWidth = 0;
	OutHeight = 0;

	if (!WindowHandle)
	{
		return;
	}

	int Width = 0, Height = 0;
	glfwGetFramebufferSize(static_cast<GLFWwindow*>(WindowHandle), &Width, &Height);

	OutWidth = Width > 0 ? static_cast<uint32_t>(Width) : 0;
	OutHeight = Height > 0 ? static_cast<uint32_t>(Height) : 0;
}

void GLFWWindow::WaitEventsTimeout(double Seconds)
{
	glfwWaitEventsTimeout(Seconds);
}

void* GLFWWindow::GetRenderHandle(void* WindowHandle)
{
	if (!WindowHandle)
	{
		return nullptr;
	}

	return glfwGetWin32Window(static_cast<GLFWwindow*>(WindowHandle));
}

void GLFWWindow::SetTitle(void* WindowHandle, const std::string& Title)
{
	if (WindowHandle)
	{
		glfwSetWindowTitle(static_cast<GLFWwindow*>(WindowHandle), Title.c_str());
	}
}

void GLFWWindow::Maximize(void* WindowHandle)
{
	if (WindowHandle)
	{
		glfwMaximizeWindow(static_cast<GLFWwindow*>(WindowHandle));
	}
}

void GLFWWindow::Restore(void* WindowHandle)
{
	if (WindowHandle)
	{
		glfwRestoreWindow(static_cast<GLFWwindow*>(WindowHandle));
	}
}

void GLFWWindow::Minimize(void* WindowHandle)
{
	if (WindowHandle)
	{
		glfwIconifyWindow(static_cast<GLFWwindow*>(WindowHandle));
	}
}

bool GLFWWindow::IsMaximized(void* WindowHandle)
{
	if (!WindowHandle)
	{
		return false;
	}

	return glfwGetWindowAttrib(static_cast<GLFWwindow*>(WindowHandle), GLFW_MAXIMIZED) == GLFW_TRUE;
}

void GLFWWindow::SetTitlebarHitTestCallback(std::function<bool(int X, int Y)> Callback)
{
	s_TitlebarHitTestCallback = std::move(Callback);
}
