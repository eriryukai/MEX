#pragma once

#include <vector>
#include <string>
#include <cstdint>

class ShaderLibrary
{
public:
	ShaderLibrary() = default;
	
	std::vector<uint8_t> Load(const std::string& name, const std::string& entryPoint) const;

	bool TryLoad(const std::string& Name, const std::string& EntryPoint, std::vector<uint8_t>& OutBytes) const;
};
