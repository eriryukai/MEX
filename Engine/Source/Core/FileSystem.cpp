// NOTE: Windows headers must be included before FileSystem.h so that its
// macro-cleanup block can undef CreateDirectory/DeleteFile/MoveFile/CopyFile.
#ifdef MORTAR_PLATFORM_WINDOWS
#include <windows.h>
#include <shlobj.h>
#endif

#include "FileSystem.h"

#include <cerrno>
#include <fstream>
#include <thread>

#include "StringUtils.h"

#ifdef MORTAR_PLATFORM_LINUX
#include <libgen.h>
#endif

#ifndef HZ_HEADLESS
#include <nfd.hpp>
#endif

#include <format>
#include <string>

#ifndef HZ_HEADLESS
// NFD hands paths back as UTF-8, while std::filesystem::path reads a plain char string in the
// active code page, which would corrupt any path with characters outside of it.
static std::filesystem::path PathFromUtf8(const char* Utf8Path)
{
	return std::filesystem::path(std::u8string(reinterpret_cast<const char8_t*>(Utf8Path)));
}
#endif

std::filesystem::path FileSystem::GetWorkingDirectory()
{
	return std::filesystem::current_path();
}

void FileSystem::SetWorkingDirectory(std::filesystem::path path)
{
	std::filesystem::current_path(path);
}

bool FileSystem::CreateDirectory(const std::filesystem::path& directory)
{
	return std::filesystem::create_directories(directory);
}

bool FileSystem::CreateDirectory(const std::string& directory)
{
	return CreateDirectory(std::filesystem::path(directory));
}

bool FileSystem::Move(const std::filesystem::path& oldFilepath, const std::filesystem::path& newFilepath)
{
	if (FileSystem::Exists(newFilepath))
		return false;

	std::filesystem::rename(oldFilepath, newFilepath);
	return true;
}

bool FileSystem::Copy(const std::filesystem::path& oldFilepath, const std::filesystem::path& newFilepath)
{
	if (FileSystem::Exists(newFilepath))
		return false;

	std::filesystem::copy(oldFilepath, newFilepath);
	return true;
}

bool FileSystem::MoveFile(const std::filesystem::path& filepath, const std::filesystem::path& dest)
{
	return Move(filepath, dest / filepath.filename());
}

bool FileSystem::CopyFile(const std::filesystem::path& filepath, const std::filesystem::path& dest)
{
	return Copy(filepath, dest / filepath.filename());
}

bool FileSystem::Rename(const std::filesystem::path& oldFilepath, const std::filesystem::path& newFilepath)
{
	return Move(oldFilepath, newFilepath);
}

bool FileSystem::RenameFilename(const std::filesystem::path& oldFilepath, const std::string& newName)
{
	std::filesystem::path newPath = oldFilepath.parent_path() / std::filesystem::path(newName + oldFilepath.extension().string());
	return Rename(oldFilepath, newPath);
}

bool FileSystem::Exists(const std::filesystem::path& filepath)
{
	return std::filesystem::exists(filepath);
}

bool FileSystem::Exists(const std::string& filepath)
{
	return std::filesystem::exists(std::filesystem::path(filepath));
}

bool FileSystem::DeleteFile(const std::filesystem::path& filepath)
{
	if (!FileSystem::Exists(filepath))
		return false;

	if (std::filesystem::is_directory(filepath))
		return std::filesystem::remove_all(filepath) > 0;
	return std::filesystem::remove(filepath);
}

bool FileSystem::IsDirectory(const std::filesystem::path& filepath)
{
	return std::filesystem::is_directory(filepath);
}

std::filesystem::path FileSystem::ExecutableDirectory()
{
#if defined(MORTAR_PLATFORM_WINDOWS)
	std::wstring path(32768, L'\0');
	const DWORD length = GetModuleFileNameW(nullptr, path.data(), static_cast<DWORD>(path.size()));
	if (length == 0 || length == path.size())
		throw std::runtime_error("Failed to resolve executable directory for shader loading.");
	path.resize(length);
	return std::filesystem::path(path).parent_path();
#else
	return std::filesystem::current_path();
#endif
}

std::filesystem::path FileSystem::GetShaderPath(const std::string& Name, const std::string& EntryPoint)
{
	const std::string FileName = Name + "_" + EntryPoint + ".dxil";
	return ExecutableDirectory() / "Shaders" / "DXIL" / FileName;
}

std::vector<uint8_t> FileSystem::ReadBinary(const std::filesystem::path& path)
{
	std::ifstream file(path, std::ios::binary | std::ios::ate);
	if (!file)
		throw std::runtime_error("Failed to open shader: " + path.string());
	const std::streamsize size = file.tellg();
	if (size <= 0)
		throw std::runtime_error("Shader is empty: " + path.string());
	std::vector<uint8_t> bytes(static_cast<size_t>(size));
	file.seekg(0);
	if (!file.read(reinterpret_cast<char*>(bytes.data()), size))
		throw std::runtime_error("Failed to read shader: " + path.string());
	return bytes;
}

FileStatus FileSystem::TryOpenFile(const std::filesystem::path& filepath)
{
	if (filepath.empty() || !FileSystem::Exists(filepath))
		return FileStatus::Invalid;

#ifdef MORTAR_PLATFORM_WINDOWS
	HANDLE handle = CreateFileW(filepath.c_str(), GENERIC_READ,
		FILE_SHARE_READ | FILE_SHARE_WRITE | FILE_SHARE_DELETE,
		nullptr, OPEN_EXISTING, FILE_ATTRIBUTE_NORMAL, nullptr);

	if (handle == INVALID_HANDLE_VALUE)
	{
		switch (GetLastError())
		{
			case ERROR_FILE_NOT_FOUND:
			case ERROR_PATH_NOT_FOUND:
			case ERROR_INVALID_NAME:
			case ERROR_INVALID_DRIVE:
				return FileStatus::Invalid;
			case ERROR_SHARING_VIOLATION:
			case ERROR_LOCK_VIOLATION:
				return FileStatus::Locked;
			default:
				return FileStatus::OtherError;
		}
	}

	CloseHandle(handle);
	return FileStatus::Success;
#else
	std::ifstream file(filepath, std::ios::binary);
	if (file.is_open())
		return FileStatus::Success;

	return errno == EACCES ? FileStatus::Locked : FileStatus::OtherError;
#endif
}

FileStatus FileSystem::TryOpenFileAndWait(const std::filesystem::path& filepath, uint64_t waitms)
{
	FileStatus fileStatus = TryOpenFile(filepath);
	if (fileStatus == FileStatus::Locked)
	{
		using namespace std::chrono_literals;
		std::this_thread::sleep_for(operator""ms((unsigned long long) waitms));
		return TryOpenFile(filepath);
	}
	return fileStatus;
}

// returns true <=> fileA was last modified more recently than fileB
bool FileSystem::IsNewer(const std::filesystem::path& fileA, const std::filesystem::path& fileB)
{
	return std::filesystem::last_write_time(fileA) > std::filesystem::last_write_time(fileB);
}

bool FileSystem::ShowFileInExplorer(const std::filesystem::path& path)
{
	auto absolutePath = std::filesystem::canonical(path);
	if (!Exists(absolutePath))
		return false;

#ifdef MORTAR_PLATFORM_WINDOWS
	std::string cmd = std::format("explorer.exe /select,\"{0}\"", absolutePath.string());
#elif defined(MORTAR_PLATFORM_LINUX)
	std::string cmd = std::format("xdg-open \"{0}\"", dirname(absolutePath.string().data()));
#endif
	system(cmd.c_str());
	return true;
}

bool FileSystem::OpenDirectoryInExplorer(const std::filesystem::path& path)
{
#ifdef MORTAR_PLATFORM_WINDOWS
	auto absolutePath = std::filesystem::canonical(path);
	if (!Exists(absolutePath))
		return false;

	ShellExecuteW(NULL, L"explore", absolutePath.c_str(), NULL, NULL, SW_SHOWNORMAL);
	return true;
#elif defined(MORTAR_PLATFORM_LINUX)
	return ShowFileInExplorer(path);
#endif		
}

bool FileSystem::OpenExternally(const std::filesystem::path& path)
{
	auto absolutePath = std::filesystem::canonical(path);
	if (!Exists(absolutePath))
		return false;

#ifdef MORTAR_PLATFORM_WINDOWS
	ShellExecuteW(NULL, L"open", absolutePath.c_str(), NULL, NULL, SW_SHOWNORMAL);
	return true;
#elif defined(MORTAR_PLATFORM_LINUX)
	std::string cmd = std::format("xdg-open \"{0}\"", absolutePath.string().data());
	system(cmd.c_str());
	return true;
#endif
}

std::filesystem::path FileSystem::GetUniqueFileName(const std::filesystem::path& filepath)
{
	if (!FileSystem::Exists(filepath))
		return filepath;

	int counter = 0;
	auto checkID = [&counter, filepath](auto checkID) -> std::filesystem::path
	{
		++counter;
		const std::string counterStr = [&counter] {
			if (counter < 10)
				return "0" + std::to_string(counter);
			else
				return std::to_string(counter);
		}();  // Pad with 0 if < 10;

		std::string newFileName = std::format("{} ({})", RemoveExtension(filepath.filename().string()), counterStr);

		if (filepath.has_extension())
			newFileName = std::format("{}{}", newFileName, filepath.extension().string());

		if (std::filesystem::exists(filepath.parent_path() / newFileName))
			return checkID(checkID);
		else
			return filepath.parent_path() / newFileName;
	};

	return checkID(checkID);
}

uint64_t FileSystem::GetLastWriteTime(const std::filesystem::path& filepath)
{
	// It's reasonably common for asset files to be missing,
	// so don't assert here, and don't TryOpenFileAndWait() on a non-existent file.
	// Missing assets may result in filepath being just the asset directory (which does exist)
	// hence check on filename.
	if (filepath.filename().empty() || !FileSystem::Exists(filepath))
	{
		return 0;
	}
	//HZ_CORE_ASSERT(FileSystem::Exists(filepath));

	if (TryOpenFileAndWait(filepath) == FileStatus::Success)
	{
		std::filesystem::file_time_type lastWriteTime = std::filesystem::last_write_time(filepath);
		return std::chrono::duration_cast<std::chrono::seconds>(lastWriteTime.time_since_epoch()).count();
	}

	//HZ_CORE_ERROR("FileSystem::GetLastWriteTime - could not open file: {}", filepath.string());
	return 0;
}

#ifndef HZ_HEADLESS
std::filesystem::path FileSystem::OpenFileDialog(const std::initializer_list<FileDialogFilterItem> inFilters)
{
	NFD::UniquePath filePath;
	nfdresult_t result = NFD::OpenDialog(filePath, (const nfdfilteritem_t*)inFilters.begin(), static_cast<nfdfiltersize_t>(inFilters.size()));

	switch (result)
	{
		case NFD_OKAY: return PathFromUtf8(filePath.get());
		case NFD_CANCEL: return "";
		case NFD_ERROR:
		{
			//HZ_CORE_VERIFY(false, "NFD-Extended threw an error: {}", NFD::GetError());
			return "";
		}
		default: return "";
	}
}

std::filesystem::path FileSystem::OpenFolderDialog(const char* initialFolder)
{
	NFD::UniquePath filePath;
	nfdresult_t result = NFD::PickFolder(filePath, initialFolder);

	switch (result)
	{
		case NFD_OKAY: return PathFromUtf8(filePath.get());
		case NFD_CANCEL: return "";
		case NFD_ERROR:
		{
			//HZ_CORE_VERIFY(false, "NFD-Extended threw an error: {}", NFD::GetError());
			return "";
		}
		default: return "";
	}
}

std::filesystem::path FileSystem::SaveFileDialog(const std::initializer_list<FileDialogFilterItem> inFilters)
{
	NFD::UniquePath filePath;
	nfdresult_t result = NFD::SaveDialog(filePath, (const nfdfilteritem_t*)inFilters.begin(), static_cast<nfdfiltersize_t>(inFilters.size()));

	switch (result)
	{
		case NFD_OKAY: return PathFromUtf8(filePath.get());
		case NFD_CANCEL: return "";
		case NFD_ERROR:
		{
			//HZ_CORE_VERIFY(false, "NFD-Extended threw an error: {}", NFD::GetError());
			return "";
		}
		default: return "";
	}
}
#endif

std::filesystem::path FileSystem::GetPersistentStoragePath()
{
#ifdef MORTAR_PLATFORM_WINDOWS
	static std::filesystem::path s_PersistentStoragePath;
	if (!s_PersistentStoragePath.empty())
		return s_PersistentStoragePath;

	// Per-user application data that roams with the user profile: %APPDATA%\MortarEngine
	PWSTR roamingFilePath = nullptr;
	const HRESULT result = SHGetKnownFolderPath(FOLDERID_RoamingAppData, KF_FLAG_DEFAULT, NULL, &roamingFilePath);
	if (result != S_OK)
	{
		CoTaskMemFree(roamingFilePath);
		return std::filesystem::path();
	}

	s_PersistentStoragePath = roamingFilePath;
	CoTaskMemFree(roamingFilePath);
	s_PersistentStoragePath /= "MortarEngine";

	std::error_code errorCode;
	std::filesystem::create_directories(s_PersistentStoragePath, errorCode);

	return s_PersistentStoragePath;
#else
	return std::filesystem::path();
#endif
}
