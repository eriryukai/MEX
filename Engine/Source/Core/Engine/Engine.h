#pragma once

#include "Subsystem/SubsystemCollections.h"

class Engine
{
public:
	Engine();
	~Engine();

	virtual void Initialize();
	virtual void Tick(float DeltaTime);
	virtual void Uninitialize();

	// Helper so gameplay code can easily grab systems
	template <typename T>
	T* GetSubsystem() const { return m_Subsystems.Get<T>(); }
private:
	SubsystemCollections m_Subsystems;
	bool m_IsRunning = true;
};

