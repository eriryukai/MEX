#pragma once
#include <string>

struct WindowSpecification
{
	std::string Title;
	unsigned int Width;
	unsigned int Height;

	WindowSpecification(const std::string& title = "Mortar Engine",
		        unsigned int width = 1280,
		        unsigned int height = 720)
		: Title(title), Width(width), Height(height)
	{
	}
};

// Interface representing a desktop system based Window
class IWindow
{
public:
	virtual ~IWindow() {}

	virtual void OnUpdate() = 0;

	virtual unsigned int GetWidth() const = 0;
	virtual unsigned int GetHeight() const = 0;

	// Window attributes
	virtual void SetVSync(bool enabled) = 0;
	virtual bool IsVSync() const = 0;

	static IWindow* Create(const WindowSpecification& props = WindowSpecification());
};