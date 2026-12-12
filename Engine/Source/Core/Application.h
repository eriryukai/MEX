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

	void Close();

	Window* GetWindow() const { return m_Window.get(); }
	Renderer* GetRenderer() const { return m_Renderer.get(); }
	Engine* GetEngine() const { return GEngine.get(); }

protected:
	virtual std::unique_ptr<Engine> CreateEngine();

private:
	ApplicationSpecification m_Specification;
	static Application* s_Instance;
	std::unique_ptr<Engine> GEngine;
	std::unique_ptr<Renderer> m_Renderer;
	bool bIsApplicationRunning = true;
	bool bFileDialogsInitialized = false;
	std::unique_ptr<Window> m_Window;
};

Application* CreateApplication(int ArgumentCount, char** Arguments);
