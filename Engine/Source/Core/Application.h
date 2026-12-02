#pragma once
#include <memory>
class Engine;
class IWindow;

struct ApplicationSpecification
{
	//std::string Name = "";
};

class Application
{
public:
	Application(const ApplicationSpecification& specification);
	virtual ~Application();

	static inline Application& Get() { return *s_Instance; }

	const ApplicationSpecification& GetSpecification() const { return m_Specification; }

	virtual void Initialize();
	virtual void Tick();
	virtual void Uninitialize(); 
private:
	ApplicationSpecification m_Specification;
	static Application* s_Instance;
	std::unique_ptr<Engine> GEngine;
	bool bIsApplicationRunning = true;
	std::unique_ptr<IWindow> m_Window;
};
