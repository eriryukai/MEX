#include "ImGui/ImGuiRenderer.h"

#include "ImGui/Colors.h"
#include "ImGui/ImGuiFonts.h"

#include "ShaderLibrary.h"

#include <print>

ImGuiRenderer::ImGuiRenderer()
{
	
}

ImGuiRenderer::~ImGuiRenderer()
{
	UnInitialize();
}

bool ImGuiRenderer::Initialize(const ImGuiSpecification& Spec)
{
	if (bInitialized)
	{
		return true;
	}

	Specification = Spec;

	IMGUI_CHECKVERSION();
	ImGui::CreateContext();

	ImGuiIO& IO = ImGui::GetIO();
	if (Specification.bEnabledKeyboardControls)
	{
		IO.ConfigFlags |= ImGuiConfigFlags_NavEnableKeyboard;
	}
	if (Specification.bEnabledGamepadControls)
	{
		IO.ConfigFlags |= ImGuiConfigFlags_NavEnableGamepad;
	}
	if (Specification.bEnabledDocking)
	{
		IO.ConfigFlags |= ImGuiConfigFlags_DockingEnable;
	}

	SetupStyles();

	if (!InitializeBackend())
	{
		ImGui::DestroyContext();
		return false;
	}

	bInitialized = true;
	return true;
}

bool ImGuiRenderer::UnInitialize()
{
	if (!bInitialized)
	{
		return true;
	}

	ImGui_ImplDX12_Shutdown();
	ImGui_ImplGlfw_Shutdown();
	ImGui::DestroyContext();
	DestroySrvHeap();

	bInitialized = false;
	return true;
}

void ImGuiRenderer::BeginFrame()
{
	if (!bInitialized)
	{
		return;
	}

	ImGui_ImplDX12_NewFrame();
	ImGui_ImplGlfw_NewFrame();
	ImGui::NewFrame();
}

void ImGuiRenderer::Render()
{
	if (!bInitialized)
	{
		return;
	}

	DrawDemoUserInterface();
}

void ImGuiRenderer::DrawDemoUserInterface()
{
	if (Specification.bShowDemoWindow)
	{
		ImGui::ShowDemoWindow();
	}
}

void ImGuiRenderer::EndFrame(ID3D12GraphicsCommandList* CommandList)
{
	if (!bInitialized || !CommandList || !m_ImGuiSRVHeap)
	{
		return;
	}

	ImGui::Render();

	ID3D12DescriptorHeap* Heaps[] = { m_ImGuiSRVHeap.Get() };
	CommandList->SetDescriptorHeaps(_countof(Heaps), Heaps);

	ImGui_ImplDX12_RenderDrawData(ImGui::GetDrawData(), CommandList);
}

void ImGuiRenderer::SetupStyles()
{
	SetupFonts();

	ImGui::StyleColorsDark();
	SetDarkThemeV2Colors();

	ImGuiStyle& Style = ImGui::GetStyle();
	Style.Colors[ImGuiCol_WindowBg] = ImVec4(0.15f, 0.15f, 0.15f, Style.Colors[ImGuiCol_WindowBg].w);
}

// The fonts Hazel's editor UI is laid out for (Hazel/ImGui/ImGuiLayer.cpp). The files are
// looked up relative to the working directory; when they are missing the built-in ImGui
// font is used instead, so a program that ships no fonts still works.
void ImGuiRenderer::SetupFonts()
{
	ImGuiEx::FontConfiguration RobotoBold;
	RobotoBold.FontName = "Bold";
	RobotoBold.FilePath = "Resources/Fonts/Roboto/Roboto-Bold.ttf";
	RobotoBold.Size = 18.0f;
	ImGuiEx::Fonts::Add(RobotoBold);

	ImGuiEx::FontConfiguration RobotoLarge;
	RobotoLarge.FontName = "Large";
	RobotoLarge.FilePath = "Resources/Fonts/Roboto/Roboto-Regular.ttf";
	RobotoLarge.Size = 24.0f;
	ImGuiEx::Fonts::Add(RobotoLarge);

	ImGuiEx::FontConfiguration RobotoDefault;
	RobotoDefault.FontName = "Default";
	RobotoDefault.FilePath = "Resources/Fonts/Roboto/Roboto-SemiMedium.ttf";
	RobotoDefault.Size = 15.0f;
	ImGuiEx::Fonts::Add(RobotoDefault, true);

	ImGuiEx::FontConfiguration RobotoMedium;
	RobotoMedium.FontName = "Medium";
	RobotoMedium.FilePath = "Resources/Fonts/Roboto/Roboto-SemiMedium.ttf";
	RobotoMedium.Size = 18.0f;
	ImGuiEx::Fonts::Add(RobotoMedium);

	ImGuiEx::FontConfiguration RobotoSmall;
	RobotoSmall.FontName = "Small";
	RobotoSmall.FilePath = "Resources/Fonts/Roboto/Roboto-SemiMedium.ttf";
	RobotoSmall.Size = 12.0f;
	ImGuiEx::Fonts::Add(RobotoSmall);

	ImGuiEx::FontConfiguration RobotoExtraSmall;
	RobotoExtraSmall.FontName = "ExtraSmall";
	RobotoExtraSmall.FilePath = "Resources/Fonts/Roboto/Roboto-SemiMedium.ttf";
	RobotoExtraSmall.Size = 10.0f;
	ImGuiEx::Fonts::Add(RobotoExtraSmall);

	ImGuiEx::FontConfiguration RobotoBoldTitle;
	RobotoBoldTitle.FontName = "BoldTitle";
	RobotoBoldTitle.FilePath = "Resources/Fonts/Roboto/Roboto-Bold.ttf";
	RobotoBoldTitle.Size = 16.0f;
	ImGuiEx::Fonts::Add(RobotoBoldTitle);
}

// Hazel's editor theme (Hazel/ImGui/ImGuiLayer.cpp).
void ImGuiRenderer::SetDarkThemeV2Colors()
{
	ImGuiStyle& Style = ImGui::GetStyle();
	ImVec4* Colours = ImGui::GetStyle().Colors;

	//========================================================
	/// Colours

	// Headers
	Colours[ImGuiCol_Header]				= ImGui::ColorConvertU32ToFloat4(Colors::Theme::groupHeader);
	Colours[ImGuiCol_HeaderHovered]			= ImGui::ColorConvertU32ToFloat4(Colors::Theme::groupHeader);
	Colours[ImGuiCol_HeaderActive]			= ImGui::ColorConvertU32ToFloat4(Colors::Theme::groupHeader);

	// Buttons
	Colours[ImGuiCol_Button]				= ImColor(56, 56, 56, 200);
	Colours[ImGuiCol_ButtonHovered]			= ImColor(70, 70, 70, 255);
	Colours[ImGuiCol_ButtonActive]			= ImColor(56, 56, 56, 150);

	// Frame BG
	Colours[ImGuiCol_FrameBg]				= ImGui::ColorConvertU32ToFloat4(Colors::Theme::propertyField);
	Colours[ImGuiCol_FrameBgHovered]		= ImGui::ColorConvertU32ToFloat4(Colors::Theme::propertyField);
	Colours[ImGuiCol_FrameBgActive]			= ImGui::ColorConvertU32ToFloat4(Colors::Theme::propertyField);

	// Tabs
	Colours[ImGuiCol_Tab]					= ImGui::ColorConvertU32ToFloat4(Colors::Theme::titlebar);
	Colours[ImGuiCol_TabHovered]			= ImColor(255, 225, 135, 30);
	Colours[ImGuiCol_TabSelected]			= ImColor(255, 225, 135, 60);
	Colours[ImGuiCol_TabSelectedOverline]	= ImColor(255, 225, 135, 60);
	Colours[ImGuiCol_TabDimmed]				= ImGui::ColorConvertU32ToFloat4(Colors::Theme::titlebar);
	Colours[ImGuiCol_TabDimmedSelected]		= Colours[ImGuiCol_TabHovered];

	// Title
	Colours[ImGuiCol_TitleBg]				= ImGui::ColorConvertU32ToFloat4(Colors::Theme::titlebar);
	Colours[ImGuiCol_TitleBgActive]			= ImGui::ColorConvertU32ToFloat4(Colors::Theme::titlebar);
	Colours[ImGuiCol_TitleBgCollapsed]		= ImVec4{ 0.15f, 0.1505f, 0.151f, 1.0f };

	// Resize Grip
	Colours[ImGuiCol_ResizeGrip]			= ImVec4(0.91f, 0.91f, 0.91f, 0.25f);
	Colours[ImGuiCol_ResizeGripHovered]		= ImVec4(0.81f, 0.81f, 0.81f, 0.67f);
	Colours[ImGuiCol_ResizeGripActive]		= ImVec4(0.46f, 0.46f, 0.46f, 0.95f);

	// Scrollbar
	Colours[ImGuiCol_ScrollbarBg]			= ImVec4(0.02f, 0.02f, 0.02f, 0.53f);
	Colours[ImGuiCol_ScrollbarGrab]			= ImVec4(0.31f, 0.31f, 0.31f, 1.0f);
	Colours[ImGuiCol_ScrollbarGrabHovered]	= ImVec4(0.41f, 0.41f, 0.41f, 1.0f);
	Colours[ImGuiCol_ScrollbarGrabActive]	= ImVec4(0.51f, 0.51f, 0.51f, 1.0f);

	// Slider
	Colours[ImGuiCol_SliderGrab]			= ImVec4(0.51f, 0.51f, 0.51f, 0.7f);
	Colours[ImGuiCol_SliderGrabActive]		= ImVec4(0.66f, 0.66f, 0.66f, 1.0f);

	// Text
	Colours[ImGuiCol_Text]					= ImGui::ColorConvertU32ToFloat4(Colors::Theme::text);

	// Checkbox
	Colours[ImGuiCol_CheckMark]				= ImGui::ColorConvertU32ToFloat4(Colors::Theme::text);

	// Separator
	Colours[ImGuiCol_Separator]				= ImGui::ColorConvertU32ToFloat4(Colors::Theme::backgroundDark);
	Colours[ImGuiCol_SeparatorActive]		= ImGui::ColorConvertU32ToFloat4(Colors::Theme::highlight);
	Colours[ImGuiCol_SeparatorHovered]		= ImColor(39, 185, 242, 150);

	// Window Background
	Colours[ImGuiCol_WindowBg]				= ImGui::ColorConvertU32ToFloat4(Colors::Theme::titlebar);
	Colours[ImGuiCol_ChildBg]				= ImGui::ColorConvertU32ToFloat4(Colors::Theme::background);
	Colours[ImGuiCol_PopupBg]				= ImGui::ColorConvertU32ToFloat4(Colors::Theme::backgroundPopup);
	Colours[ImGuiCol_Border]				= ImGui::ColorConvertU32ToFloat4(Colors::Theme::backgroundDark);

	// Tables
	Colours[ImGuiCol_TableHeaderBg]			= ImGui::ColorConvertU32ToFloat4(Colors::Theme::groupHeader);
	Colours[ImGuiCol_TableBorderLight]		= ImGui::ColorConvertU32ToFloat4(Colors::Theme::backgroundDark);

	// Menubar
	Colours[ImGuiCol_MenuBarBg]				= ImVec4{ 0.0f, 0.0f, 0.0f, 0.0f };

	//========================================================
	/// Style
	Style.FrameRounding = 2.5f;
	Style.FrameBorderSize = 1.0f;
	Style.IndentSpacing = 11.0f;
}

bool ImGuiRenderer::InitializeBackend()
{
	if (!Specification.WindowHandle || !Specification.Device || !Specification.CommandQueue)
	{
		std::print("[ImGuiRenderer] Initialize failed: missing window or renderer resources.\n");
		return false;
	}

	// GLFW owns the window, so the platform backend hooks GLFW's input callbacks and
	// receives events through the engine's existing glfwPollEvents() pump.
	if (!ImGui_ImplGlfw_InitForOther(static_cast<GLFWwindow*>(Specification.WindowHandle), true))
	{
		std::print("[ImGuiRenderer] ImGui_ImplGlfw_InitForOther failed.\n");
		return false;
	}

	if (!CreateSrvHeap())
	{
		ImGui_ImplGlfw_Shutdown();
		return false;
	}

	ImGui_ImplDX12_InitInfo InitInfo = {};
	InitInfo.Device = Specification.Device;
	InitInfo.CommandQueue = Specification.CommandQueue;
	InitInfo.NumFramesInFlight = static_cast<int>(Specification.NumFramesInFlight);
	InitInfo.RTVFormat = Specification.RTVFormat;
	InitInfo.DSVFormat = Specification.DSVFormat;
	InitInfo.UserData = this;
	InitInfo.SrvDescriptorHeap = m_ImGuiSRVHeap.Get();
	InitInfo.SrvDescriptorAllocFn = &ImGuiRenderer::SrvDescriptorAlloc;
	InitInfo.SrvDescriptorFreeFn = &ImGuiRenderer::SrvDescriptorFree;

	// Draw ImGui with the shaders authored in Engine/Shaders/ImGui.cs when the build left their
	// blobs next to the executable. Without them imgui_impl_dx12 compiles its built-in HLSL.
	const bool bHasPrecompiledShaders = LoadPrecompiledShaders();
#if defined(IMGUI_IMPL_DX12_HAS_PRECOMPILED_SHADERS)
	if (bHasPrecompiledShaders)
	{
		InitInfo.VertexShaderBytecode = VertexShaderBytecode.data();
		InitInfo.VertexShaderBytecodeSize = VertexShaderBytecode.size();
		InitInfo.PixelShaderBytecode = PixelShaderBytecode.data();
		InitInfo.PixelShaderBytecodeSize = PixelShaderBytecode.size();
		// Register spaces of the generated HLSL: Yotsuba puts [register("b0")] in space0,
		// [register("t0")] in space1 and [register("s0")] in space2.
		InitInfo.ConstantBufferRegisterSpace = 0;
		InitInfo.TextureRegisterSpace = 1;
		InitInfo.SamplerRegisterSpace = 2;
	}
#endif

	if (!ImGui_ImplDX12_Init(&InitInfo))
	{
		std::print("[ImGuiRenderer] ImGui_ImplDX12_Init failed.\n");
		DestroySrvHeap();
		ImGui_ImplGlfw_Shutdown();
		return false;
	}

#if defined(IMGUI_IMPL_DX12_HAS_PRECOMPILED_SHADERS)
	if (bHasPrecompiledShaders)
	{
		// Build the pipeline now rather than on the first frame, so this reports the shaders that really
		// draw: imgui_impl_dx12 falls back to its built-in HLSL when the device rejects the blobs.
		const bool bDeviceObjectsCreated = ImGui_ImplDX12_CreateDeviceObjects();
		if (!bDeviceObjectsCreated)
		{
			std::print("[ImGuiRenderer] Warning: ImGui_ImplDX12_CreateDeviceObjects failed. imgui_impl_dx12 tries again on the first frame.\n");
		}
		else if (ImGui_ImplDX12_IsUsingPrecompiledShaders())
		{
			std::print("[ImGuiRenderer] ImGui is drawn with the Yotsuba shaders (ImGui_VSMain.dxil {} bytes, ImGui_PSMain.dxil {} bytes).\n",
				VertexShaderBytecode.size(), PixelShaderBytecode.size());
		}
		else
		{
			std::print("[ImGuiRenderer] Warning: the device rejected the Yotsuba ImGui shaders. ImGui is drawn with the built-in imgui_impl_dx12 shaders.\n");
		}
	}
#endif

	return true;
}

// Reads the blobs the build compiled from Engine/Shaders/ImGui.cs into "<exe dir>/Shaders/DXIL".
// Both are needed. A missing or empty one means: use the built-in shaders.
bool ImGuiRenderer::LoadPrecompiledShaders()
{
	VertexShaderBytecode.clear();
	PixelShaderBytecode.clear();

#if defined(IMGUI_IMPL_DX12_HAS_PRECOMPILED_SHADERS)
	ShaderLibrary Library;
	const bool bLoaded = Library.TryLoad("ImGui", "VSMain", VertexShaderBytecode)
		&& Library.TryLoad("ImGui", "PSMain", PixelShaderBytecode);
	if (!bLoaded)
	{
		VertexShaderBytecode.clear();
		PixelShaderBytecode.clear();
		std::print("[ImGuiRenderer] Warning: Yotsuba ImGui shaders not loaded (Shaders/DXIL/ImGui_VSMain.dxil or ImGui_PSMain.dxil is missing or empty). ImGui is drawn with the built-in imgui_impl_dx12 shaders.\n");
		return false;
	}

	return true;
#else
	// A stock imgui_impl_dx12 compiles its own HLSL and has no way to take shader bytecode.
	std::print("[ImGuiRenderer] Warning: this imgui_impl_dx12 does not accept precompiled shaders. ImGui is drawn with its built-in shaders.\n");
	return false;
#endif
}

bool ImGuiRenderer::CreateSrvHeap()
{
	D3D12_DESCRIPTOR_HEAP_DESC Desc = {};
	Desc.NumDescriptors = SrvHeapSize;
	Desc.Type = D3D12_DESCRIPTOR_HEAP_TYPE_CBV_SRV_UAV;
	Desc.Flags = D3D12_DESCRIPTOR_HEAP_FLAG_SHADER_VISIBLE;

	HRESULT hr = Specification.Device->CreateDescriptorHeap(&Desc, IID_PPV_ARGS(&m_ImGuiSRVHeap));
	if (FAILED(hr))
	{
		std::print("[ImGuiRenderer] Failed to create the SRV descriptor heap.\n");
		return false;
	}

	m_ImGuiSRVCpuStart = m_ImGuiSRVHeap->GetCPUDescriptorHandleForHeapStart();
	m_ImGuiSRVGpuStart = m_ImGuiSRVHeap->GetGPUDescriptorHandleForHeapStart();
	m_ImGuiSRVHandleIncrement = Specification.Device->GetDescriptorHandleIncrementSize(D3D12_DESCRIPTOR_HEAP_TYPE_CBV_SRV_UAV);

	m_FreeSrvIndices.clear();
	m_FreeSrvIndices.reserve(SrvHeapSize);
	// Push in reverse so the first allocation hands out descriptor 0.
	for (uint32_t Index = SrvHeapSize; Index > 0; --Index)
	{
		m_FreeSrvIndices.push_back(Index - 1);
	}

	return true;
}

void ImGuiRenderer::DestroySrvHeap()
{
	m_FreeSrvIndices.clear();
	m_ImGuiSRVHeap.Reset();
}

void ImGuiRenderer::AllocateSrvDescriptor(D3D12_CPU_DESCRIPTOR_HANDLE* OutCpu, D3D12_GPU_DESCRIPTOR_HANDLE* OutGpu)
{
	if (m_FreeSrvIndices.empty())
	{
		OutCpu->ptr = 0;
		OutGpu->ptr = 0;
		return;
	}

	const uint32_t Index = m_FreeSrvIndices.back();
	m_FreeSrvIndices.pop_back();

	OutCpu->ptr = m_ImGuiSRVCpuStart.ptr + static_cast<SIZE_T>(Index) * m_ImGuiSRVHandleIncrement;
	OutGpu->ptr = m_ImGuiSRVGpuStart.ptr + static_cast<UINT64>(Index) * m_ImGuiSRVHandleIncrement;
}

void ImGuiRenderer::FreeSrvDescriptor(D3D12_CPU_DESCRIPTOR_HANDLE Cpu, D3D12_GPU_DESCRIPTOR_HANDLE Gpu)
{
	(void)Gpu;

	if (Cpu.ptr == 0 || m_ImGuiSRVHandleIncrement == 0)
	{
		return;
	}

	const uint32_t Index = static_cast<uint32_t>((Cpu.ptr - m_ImGuiSRVCpuStart.ptr) / m_ImGuiSRVHandleIncrement);
	m_FreeSrvIndices.push_back(Index);
}

void ImGuiRenderer::SrvDescriptorAlloc(ImGui_ImplDX12_InitInfo* Info, D3D12_CPU_DESCRIPTOR_HANDLE* OutCpu, D3D12_GPU_DESCRIPTOR_HANDLE* OutGpu)
{
	static_cast<ImGuiRenderer*>(Info->UserData)->AllocateSrvDescriptor(OutCpu, OutGpu);
}

void ImGuiRenderer::SrvDescriptorFree(ImGui_ImplDX12_InitInfo* Info, D3D12_CPU_DESCRIPTOR_HANDLE Cpu, D3D12_GPU_DESCRIPTOR_HANDLE Gpu)
{
	static_cast<ImGuiRenderer*>(Info->UserData)->FreeSrvDescriptor(Cpu, Gpu);
}
