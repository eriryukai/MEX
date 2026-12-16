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

// Converts one wide command line argument to UTF-8, the encoding CreateApplication() expects.
static std::string ToUtf8(const std::wstring& WideString)
{
	if (WideString.empty())
	{
		return std::string();
	}

	const int Length = WideCharToMultiByte(CP_UTF8, 0, WideString.c_str(), static_cast<int>(WideString.size()), nullptr, 0, nullptr, nullptr);
	std::string Result(static_cast<size_t>(Length), '\0');
	WideCharToMultiByte(CP_UTF8, 0, WideString.c_str(), static_cast<int>(WideString.size()), Result.data(), Length, nullptr, nullptr);
	return Result;
}

int WINAPI WinMain(_In_ HINSTANCE hInstance, _In_opt_ HINSTANCE hPrevInstance, _In_ LPSTR lpCmdLine, _In_ int nCmdShow)
{
	(void)hPrevInstance;
	(void)lpCmdLine;
	(void)nCmdShow;

#if _DEBUG
	launchDebugger();
#endif

	// The command line as UTF-8 argc/argv. Arguments[0] is the executable.
	std::vector<std::string> Arguments;
	int WideArgumentCount = 0;
	LPWSTR* WideArguments = CommandLineToArgvW(GetCommandLineW(), &WideArgumentCount);
	if (WideArguments != nullptr)
	{
		for (int Index = 0; Index < WideArgumentCount; ++Index)
		{
			Arguments.push_back(ToUtf8(WideArguments[Index]));
		}

		// You MUST free the memory allocated by CommandLineToArgvW
		LocalFree(WideArguments);
	}

	std::vector<char*> ArgumentPointers;
	for (std::string& Argument : Arguments)
	{
		ArgumentPointers.push_back(Argument.data());
	}

	void* PlatformData = static_cast<void*>(hInstance);

	Application* App = CreateApplication(static_cast<int>(ArgumentPointers.size()), ArgumentPointers.data());
	if (!App)
	{
		return 1;
	}

	App->Initialize(PlatformData);
	App->Tick();
	App->Uninitialize();
	delete App;
	return 0;
}

#endif // MORTAR_PLATFORM_WINDOWS
