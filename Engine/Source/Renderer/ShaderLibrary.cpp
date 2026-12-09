#include "ShaderLibrary.h"
#include "FileSystem.h"

#include <fstream>

std::vector<uint8_t> ShaderLibrary::Load(const std::string& Name, const std::string& EntryPoint) const
{
	return FileSystem::ReadBinary(FileSystem::GetShaderPath(Name, EntryPoint));
}

bool ShaderLibrary::TryLoad(const std::string& Name, const std::string& EntryPoint, std::vector<uint8_t>& OutBytes) const
{
	OutBytes.clear();

	std::ifstream File(FileSystem::GetShaderPath(Name, EntryPoint), std::ios::binary | std::ios::ate);
	if (!File)
	{
		return false;
	}

	const std::streamsize Size = File.tellg();
	if (Size <= 0)
	{
		return false;
	}

	OutBytes.resize(static_cast<size_t>(Size));
	File.seekg(0);
	if (!File.read(reinterpret_cast<char*>(OutBytes.data()), Size))
	{
		OutBytes.clear();
		return false;
	}

	return true;
}
