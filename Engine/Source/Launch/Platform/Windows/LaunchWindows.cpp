// Copyright (c) CreationArt. All Rights Reserved.

#ifdef MORTAR_PLATFORM_WINDOWS

#include <windows.h>

int WINAPI WinMain(_In_ HINSTANCE hInstance, _In_opt_ HINSTANCE hPrevInstance, _In_ LPSTR lpCmdLine, _In_ int nCmdShow)
{
	(void)hInstance;
	(void)hPrevInstance;
	(void)lpCmdLine;
	(void)nCmdShow;

	int Result;
	__try
	{
		Result = 0;
	}
	__except (EXCEPTION_EXECUTE_HANDLER)
	{
		Result = 1;
	}
	return Result;
}

#endif // MORTAR_PLATFORM_WINDOWS
