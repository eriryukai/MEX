#include "Application.h"

#include "Renderer.h"
#include "RendererFactory.h"
#include "Engine/Engine.h"
#include "OS/Window/Window.h"

#include <chrono>

#ifndef HZ_HEADLESS
#include <nfd.hpp>
#endif

Application* Application::s_Instance = nullptr;

Application::Application(const ApplicationSpecification& specification)
	: m_Specification(specification)
{
	s_Instance = this;
}

Application::~Application()
{
	if (s_Instance == this)
	{
		s_Instance = nullptr;
	}
}

std::unique_ptr<Engine> Application::CreateEngine()
{
	return std::make_unique<Engine>();
}

void Application::Initialize(void* PlatformData)
{
	WindowSpecification WindowSpec = m_Specification.Window;
	WindowSpec.SetPlatformData(PlatformData);

	m_Window = std::make_unique<Window>();
	if (!m_Window->Create(WindowSpec))
	{
		m_Window.reset();
		bIsApplicationRunning = false;
		return;
	}

	m_Renderer = std::make_unique<Renderer>();
	m_Renderer->Initialize(m_Window.get(), m_Specification.bEnabledImGui);
	if (!m_Renderer->IsInitialized())
	{
		m_Renderer.reset();
		m_Window.reset();
		bIsApplicationRunning = false;
		return;
	}

	m_Renderer->GetFactory()->SetVSyncEnabled(m_Specification.VSync);

#ifndef HZ_HEADLESS
	// The native file dialogs behind FileSystem::OpenFileDialog and friends do not work until NFD is initialized.
	bFileDialogsInitialized = NFD::Init() == NFD_OKAY;
#endif

	// The engine comes last, so that it can use the window, the renderer and ImGui while it initializes.
	GEngine = CreateEngine();
	GEngine->Initialize();
}

void Application::Tick()
{
	using Clock = std::chrono::steady_clock;
	Clock::time_point LastFrameTime = Clock::now();

	while (bIsApplicationRunning)
	{
		if (!m_Window || !m_Renderer || !GEngine)
		{
			return;
		}

		m_Window->PumpMessages();
		if (m_Window->ShouldClose())
		{
			Close();
			break;
		}

		const Clock::time_point Now = Clock::now();
		const float DeltaTime = std::chrono::duration<float>(Now - LastFrameTime).count();
		LastFrameTime = Now;

		GEngine->Tick(DeltaTime);

		if (!m_Renderer->IsInitialized())
		{
			return;
		}

		uint32_t width = 0, height = 0;
		m_Window->PollFramebufferSize(width, height);
		if (width == 0 || height == 0)
		{
			// Minimized or occluded: idle instead of spinning a 100% CPU loop.
			m_Window->WaitEventsTimeout(0.05);
			continue;
		}

		if (m_Renderer->GetFactory()->GetWindowDimensionsWidth() != width ||
			m_Renderer->GetFactory()->GetWindowDimensionsHeight() != height)
		{
			m_Renderer->GetFactory()->SetWindowDimensions(width, height);
			m_Renderer->GetFactory()->ResizeSwapChain();
		}

		m_Renderer->BeginRender();
		// @TODO: DrawCalls from game simulation to renderer.
		if (m_Renderer->IsImGuiEnabled())
		{
			m_Renderer->BeginImGui();
			GEngine->OnImGuiRender();
			m_Renderer->EndImGui();
		}
		m_Renderer->EndRender();
		m_Renderer->Present();
	}
}

void Application::Uninitialize()
{
	if (GEngine)
	{
		GEngine->Uninitialize();
		GEngine.reset();
	}

#ifndef HZ_HEADLESS
	if (bFileDialogsInitialized)
	{
		NFD::Quit();
		bFileDialogsInitialized = false;
	}
#endif

	m_Renderer.reset();
	m_Window.reset();
}

void Application::Close()
{
	bIsApplicationRunning = false;
}
