#include "Engine.h"

Engine::Engine()
{
}

Engine::~Engine()
{
}

void Engine::Initialize()
{
    /*Register subsystems
	*
    * Adding a new subsystem is just one line here:
    * m_Subsystems.Register<AudioSubsystem>();
    * 
	*/

    m_Subsystems.InitializeAll();
}

void Engine::Tick(float DeltaTime)
{
    m_Subsystems.TickAll(DeltaTime);
}

void Engine::Uninitialize()
{
    m_Subsystems.ShutdownAll();
}

void Engine::OnImGuiRender()
{
}
