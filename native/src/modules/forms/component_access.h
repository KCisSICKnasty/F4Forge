#pragma once

#include "engine_access.h"
#include <concepts>

namespace f4forge::forms {

// Always dispatch through the base interface. Several derived components hide
// the owner-aware overload when they override the single-argument one.
template<class Base, class Owner, std::derived_from<Base> Component>
struct ComponentAccess final {
    static void Initialize(Component& component)
    {
        RequireEngineThread();
        component.InitializeDataComponent();
    }

    static void Finish(Component& component)
    {
        RequireEngineThread();
        component.InitComponent();
    }

    static void Clear(Component& component)
    {
        RequireEngineThread();
        component.ClearDataComponent();
    }

    static void Copy(Component& destination, Component& source)
    {
        Validate(destination, source);
        static_cast<Base&>(destination).CopyComponent(&source);
    }

    static void CopyForOwner(Component& destination, Component& source, Owner& owner)
    {
        Validate(destination, source);
        static_cast<Base&>(destination).CopyComponent(&source, &owner);
    }

private:
    static void Validate(Component& destination, Component& source)
    {
        RequireEngineThread();
        if (&destination == &source || destination.GetFormComponentType() != source.GetFormComponentType()) {
            throw std::invalid_argument("Component copy requires distinct, matching components.");
        }
        if constexpr (std::same_as<Component, Owner>) {
            if (destination.GetFormType() != source.GetFormType()) {
                throw std::invalid_argument("Form component types must match.");
            }
        }
    }
};

// Deliberately separate the engine phases. A caller must load or configure
// data between initialization and the post-load item callback.
template<class Form>
struct RecordLifecycle final {
    static void Initialize(Form& destination)
    {
        RequireEngineThread();
        destination.InitializeData();
    }

    static void Copy(Form& destination, Form& source)
    {
        RequireEngineThread();
        if (&destination == &source || destination.GetFormType() != source.GetFormType()) {
            throw std::invalid_argument("A distinct record of the same type is required.");
        }
        destination.Copy(&source);
    }

    static void Finish(Form& destination)
    {
        RequireEngineThread();
        destination.InitItemImpl();
    }

    static void Clear(Form& destination)
    {
        RequireEngineThread();
        destination.ClearData();
    }
};

}
