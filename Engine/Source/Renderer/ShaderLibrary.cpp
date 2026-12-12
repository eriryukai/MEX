#include "ShaderLibrary.h"
#include "GraphicUtility.h"
#include <filesystem>

namespace
{
	// Where the build puts the compiled shaders: "<exe dir>/Shaders/DXIL/<Name>_<EntryPoint>.dxil".
	std::filesystem::path GetShaderPath(const std::string& Name, const std::string& EntryPoint)
	{
		const std::string FileName = Name + "_" + EntryPoint + ".dxil";
		return GraphicUtility::ExecutableDirectory() / "Shaders" / "DXIL" / FileName;
	}
}

std::vector<uint8_t> ShaderLibrary::Load(const std::string& name, const std::string& entryPoint) const
{
	return GraphicUtility::ReadBinary(GetShaderPath(name, entryPoint));
}

bool ShaderLibrary::TryLoad(const std::string& Name, const std::string& EntryPoint, std::vector<uint8_t>& OutBytes) const
{
	OutBytes.clear();

	std::ifstream File(GetShaderPath(Name, EntryPoint), std::ios::binary | std::ios::ate);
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
