// Copyright (c) CreationArt. All Rights Reserved.

#include "Application.h"

#ifndef MORTAR_WITH_EDITOR

Application* CreateApplication(int ArgumentCount, char** Arguments)
{
	(void)ArgumentCount;
	(void)Arguments;

	ApplicationSpecification Specification;
	Specification.Window.SetTitle("MortarEngine");
	Specification.Window.SetWidth(1280);
	Specification.Window.SetHeight(720);
	Specification.Window.SetStartMaximized(true);
	Specification.Window.SetResizable(true);
	Specification.Window.SetDecorated(true);
	Specification.VSync = true;
	Specification.bEnabledImGui = true;

	return new Application(Specification);
}

#endif // MORTAR_WITH_EDITOR
