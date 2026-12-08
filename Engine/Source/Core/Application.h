#pragma once
#include <memory>

#include "OS/Window/WindowTypes.h"
class Engine;
class Window;
class Renderer;


struct ApplicationSpecification
{
	WindowSpecification Window;
	bool bEnabledImGui = false;
	bool VSync = true;
};

class Application
{
public:
	Application(const ApplicationSpecification& specification);
	virtual ~Application();

	static inline Application& Get() { return *s_Instance; }
	static Application* GetInstance() { return s_Instance; }

	const ApplicationSpecification& GetSpecification() const { return m_Specification; }

	virtual void Initialize(void* PlatformData = nullptr);
	virtual void Tick();
	virtual void Uninitialize(); 
private:
	ApplicationSpecification m_Specification;
	static Application* s_Instance;
	std::unique_ptr<Engine> GEngine;
	std::unique_ptr<Renderer> m_Renderer;
	bool bIsApplicationRunning = true;
	std::unique_ptr<Window> m_Window;
};
