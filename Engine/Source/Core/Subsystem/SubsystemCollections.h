#pragma once
#include <unordered_map>
#include <vector>
#include <typeindex>
#include <memory>
#include <cassert>
#include "Subsystem/Subsystem.h"

class SubsystemCollections {
private:
    std::unordered_map<std::type_index, Subsystem*> m_SubsystemMap;
    std::vector<std::unique_ptr<Subsystem>> m_OrderedSubsystems;

public:
    // Register and instantiate a subsystem
    template <typename T, typename... Args>
    T* Register(Args&&... args) {
        static_assert(std::is_base_of<Subsystem, T>::value, "T must inherit from Subsystem");

        auto instance = std::make_unique<T>(std::forward<Args>(args)...);
        if (!instance->ShouldCreate()) {
            return nullptr;
        }

        T* rawPtr = instance.get();
        std::type_index typeIdx(typeid(T));

        assert(m_SubsystemMap.find(typeIdx) == m_SubsystemMap.end() && "Subsystem already registered!");

        m_SubsystemMap[typeIdx] = rawPtr;
        m_OrderedSubsystems.push_back(std::move(instance));
        return rawPtr;
    }

    // Retrieve a subsystem safely
    template <typename T>
    T* Get() const {
        auto it = m_SubsystemMap.find(std::type_index(typeid(T)));
        if (it != m_SubsystemMap.end()) {
            return static_cast<T*>(it->second);
        }
        return nullptr;
    }

    void InitializeAll() {
        for (auto& sub : m_OrderedSubsystems) {
            sub->Initialize(*this);
        }
    }

    void TickAll(float deltaTime) {
        for (auto& sub : m_OrderedSubsystems) {
            sub->Tick(deltaTime);
        }
    }

    void ShutdownAll() {
        // Always shut down in reverse order of creation
        for (auto it = m_OrderedSubsystems.rbegin(); it != m_OrderedSubsystems.rend(); ++it) {
            (*it)->Uninitialize();
        }
        m_SubsystemMap.clear();
        m_OrderedSubsystems.clear();
    }
};