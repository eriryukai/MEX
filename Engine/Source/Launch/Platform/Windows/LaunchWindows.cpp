// Copyright (c) CreationArt. All Rights Reserved.

#ifdef MORTAR_PLATFORM_WINDOWS

#include <sstream>
#include <string>
#include <vector>
#include <windows.h>

#include "Application.h"

bool launchDebugger()
{
	// Get System directory, typically c:\windows\system32
	std::wstring systemDir(MAX_PATH + 1, '\0');
	auto nChars = GetSystemDirectoryW(&systemDir[0], (UINT)systemDir.length());
	if (nChars == 0) return false; // failed to get system directory
	systemDir.resize(nChars);

	// Get process ID and create the command line
	DWORD pid = GetCurrentProcessId();
	std::wostringstream s;
	s << systemDir << L"\\vsjitdebugger.exe -p " << pid;
	std::wstring cmdLine = s.str();

	// Start debugger process
	STARTUPINFOW si;
	ZeroMemory(&si, sizeof(si));
	si.cb = sizeof(si);

	PROCESS_INFORMATION pi;
	ZeroMemory(&pi, sizeof(pi));

	if (!CreateProcessW(NULL, &cmdLine[0], NULL, NULL, FALSE, 0, NULL, NULL, &si, &pi)) return false;

	// Close debugger process handles to eliminate resource leak
	CloseHandle(pi.hThread);
	CloseHandle(pi.hProcess);

	// Wait for the debugger to attach
	while (!IsDebuggerPresent()) Sleep(100);

	// Stop execution so the debugger can take over
	//DebugBreak();
	return true;
}

int WINAPI WinMain(_In_ HINSTANCE hInstance, _In_opt_ HINSTANCE hPrevInstance, _In_ LPSTR lpCmdLine, _In_ int nCmdShow)
{
	(void)hInstance;
	(void)hPrevInstance;
	(void)lpCmdLine;
	(void)nCmdShow;

#if _DEBUG
	launchDebugger();
#endif
	int argc = 0;
	// Retrieve and parse the full command line
	LPWSTR* argv = CommandLineToArgvW(GetCommandLineW(), &argc);

	if (argv != nullptr) {
		// Optional: Copy into a modern C++ container
		std::vector<std::wstring> args(argv, argv + argc);

		
		for (int i = 1; i < argc; ++i) {
			// Process args[i]
		}
		

		// You MUST free the memory allocated by CommandLineToArgvW
		LocalFree(argv);
	}

	void* PlatformData = static_cast<void*>(hInstance);

	ApplicationSpecification Specification;
	Specification.Window.SetTitle("MortarEngine");
	Specification.Window.SetWidth(1280);
	Specification.Window.SetHeight(720);
	Specification.Window.SetStartMaximized(true);
	Specification.Window.SetResizable(true);
	Specification.Window.SetDecorated(true);
	Specification.VSync = true;
	Specification.bEnabledImGui = true;
	Application* app = new Application(Specification);
	app->Initialize(PlatformData);
	app->Tick();
	app->Uninitialize();
	delete app;
	return 0;
}

#endif // MORTAR_PLATFORM_WINDOWS
