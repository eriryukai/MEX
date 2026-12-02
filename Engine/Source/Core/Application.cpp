#include "Application.h"
#include "Engine/Engine.h"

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
	GEngine = std::make_unique<Engine>();
	GEngine->Initialize();
}

void Application::Tick()
{
	while (bIsApplicationRunning)
	{
		float DeltaTime = 0.0f;
		GEngine->Tick(DeltaTime);
	}
}

void Application::Uninitialize()
{
	GEngine->Uninitialize();
}
