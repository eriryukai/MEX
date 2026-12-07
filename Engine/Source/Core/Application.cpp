#include "Application.h"

#include "Renderer.h"
#include "RendererFactory.h"
#include "Engine/Engine.h"
#include "OS/Window/Window.h"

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

void Application::Initialize(void* PlatformData)
{
	WindowSpecification WindowSpec = m_Specification.Window;
	WindowSpec.SetPlatformData(PlatformData);

	m_Window = std::make_unique<Window>();
	if (!m_Window->Create(WindowSpec))
	{
		m_Window.reset();
		return;
	}

	GEngine = std::make_unique<Engine>();
	GEngine->Initialize();

	m_Renderer = std::make_unique<Renderer>();
	m_Renderer->Initialize(m_Window.get());
	if (!m_Renderer->IsInitialized())
	{
		m_Renderer.reset();
		m_Window.reset();
		return;
	}

	m_Renderer->GetFactory()->SetVSyncEnabled(m_Specification.VSync);
}

void Application::Tick()
{
	while (bIsApplicationRunning)
	{
		float DeltaTime = 0.0f;
		if (m_Window)
		{
			m_Window->PumpMessages();
			if (m_Window->ShouldClose())
			{
				//Close();
			}
		}

		GEngine->Tick(DeltaTime);

		if (m_Renderer)
		{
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
				return;
			}

			if (m_Renderer->GetFactory()->GetWindowDimensionsWidth() != width ||
				m_Renderer->GetFactory()->GetWindowDimensionsHeight() != height)
			{
				m_Renderer->GetFactory()->SetWindowDimensions(width, height);
				m_Renderer->GetFactory()->ResizeSwapChain();
			}

			m_Renderer->BeginRender();
			// @TODO: DrawCalls from game simulation to renderer.
			if (GetSpecification().bEnabledImGui)
			{
				m_Renderer->RenderImGui();
			}
			m_Renderer->EndRender();
			m_Renderer->Present();
		}
	}
}

void Application::Uninitialize()
{
	m_Renderer.reset();
	GEngine->Uninitialize();
	m_Window.reset();
}
