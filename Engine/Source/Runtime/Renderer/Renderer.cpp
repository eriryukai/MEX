// Copyright (c) CreationArt. All Rights Reserved.

#include "Renderer.h"
#include "Build/BuildMode.h"
#include "OS/Window/Window.h"
#include "RendererFactory.h"
#include "ImGui/ImGuiRenderer.h"
#include <print>

Renderer::Renderer()
{
}

Renderer::~Renderer()
{
	UnInitialize();
}

void Renderer::Initialize(Window* window, bool bEnableImGui)
{
	if (IsInitialized())
	{
		return;
	}

	m_RendererFactory = std::make_unique<RendererFactory>();
	m_RendererFactory->SetWindow(window);

	if (!InitializeRHI())
	{
		m_RendererFactory->UnInitialize();
		m_RendererFactory.reset();
		bInitialize = false;
		return;
	}

	// The overlay borrows the window and the RHI's device/queue. It owns its own SRV heap.
	if (window && bEnableImGui)
	{
		ImGuiSpecification ImGuiSpec;
		ImGuiSpec.bEnabledKeyboardControls = true;
		ImGuiSpec.bEnabledDocking = true;
		// Placeholder UI for EngineMode, which has none of its own yet. ToolMode draws the editor's.
		ImGuiSpec.bShowDemoWindow = IsEngineMode();
		ImGuiSpec.WindowHandle = window->GetNativeHandle();
		ImGuiSpec.Device = m_RendererFactory->GetDevice();
		ImGuiSpec.CommandQueue = m_RendererFactory->GetCommandQueue();
		ImGuiSpec.NumFramesInFlight = m_RendererFactory->GetFramesInFlight();
		ImGuiSpec.RTVFormat = m_RendererFactory->GetRTVFormat();
		ImGuiSpec.DSVFormat = DXGI_FORMAT_UNKNOWN;

		m_ImGuiRenderer = std::make_unique<ImGuiRenderer>();
		if (!m_ImGuiRenderer->Initialize(ImGuiSpec))
		{
			std::print("[Renderer] Failed to initialize the ImGui overlay.\n");
			m_ImGuiRenderer.reset();
		}
	}

	bInitialize = true;
}

void Renderer::UnInitialize()
{
	if (!IsInitialized())
	{
		return;
	}

	// Tear down the overlay before the RHI resources it borrows (device, heap, window).
	m_ImGuiRenderer.reset();

	if (m_RendererFactory)
	{
		m_RendererFactory->UnInitialize();
		m_RendererFactory.reset();
	}

	bInitialize = false;
}

void Renderer::BeginRender()
{
	if (m_RendererFactory)
	{
		m_RendererFactory->BeginFrame();
	}
}

void Renderer::EndRender()
{
	if (m_RendererFactory)
	{
		m_RendererFactory->EndFrame();
	}
}

void Renderer::Present()
{
	if (m_RendererFactory)
	{
		m_RendererFactory->PresentFrame();
	}
}

bool Renderer::IsImGuiEnabled() const
{
	return m_ImGuiRenderer && m_ImGuiRenderer->IsInitialized() && m_RendererFactory;
}

void Renderer::BeginImGui()
{
	if (!IsImGuiEnabled())
	{
		return;
	}

	m_ImGuiRenderer->BeginFrame();
	m_ImGuiRenderer->Render();
}

void Renderer::EndImGui()
{
	if (!IsImGuiEnabled())
	{
		return;
	}

	m_ImGuiRenderer->EndFrame(m_RendererFactory->GetCommandList());
}

bool Renderer::InitializeRHI()
{
	m_RendererFactory->Initialize();
	return m_RendererFactory->IsRHIValid();
}
