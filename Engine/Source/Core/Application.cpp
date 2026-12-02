#include "Application.h"
#include "Engine/Engine.h"
#include "Window/Window.h"

Application* Application::s_Instance = nullptr;

Application::Application(const ApplicationSpecification& specification)
	: m_Specification(specification)
{
	s_Instance = this;
}

Application::~Application()
{
}

void Application::Initialize()
{
	m_Window = std::unique_ptr<IWindow>(IWindow::Create());
	GEngine = std::make_unique<Engine>();
	GEngine->Initialize();
}

void Application::Tick()
{
	while (bIsApplicationRunning)
	{
		float DeltaTime = 0.0f;
		m_Window->OnUpdate();
		GEngine->Tick(DeltaTime);
	}
}

void Application::Uninitialize()
{
	GEngine->Uninitialize();
}
