#pragma once

class SubsystemCollections;

class Subsystem
{
public:
	Subsystem();
	virtual ~Subsystem();

	virtual void Initialize(SubsystemCollections& collection);
	virtual void Tick(float DeltaTime);
	virtual void Uninitialize();

	// Optional: Control whether this subsystem should spin up
	virtual bool ShouldCreate() const { return true; }
};

