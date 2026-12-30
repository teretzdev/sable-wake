# Superseded Note

This document reflects the older in-repo module implementation direction and is now historical context only.

The authoritative module-system reference is `ModuleSystemSourceOfTruth.md` at the repo root.

The active execution plan is `ModuleSystemImplementationRoadmap.md` at the repo root.

Where this document conflicts with the newer documents, follow the newer documents.

# Module System Implementation

This directory contains the implementation of the unified module system for the Medieval Town project, following the design specifications in `ModuleSystemDesign.md`.

## Architecture Overview

The module system provides a flexible, extensible framework for managing independent modules within the Unity project, specifically for the Civil-AI System and Dialogue System.

## Directory Structure

```
Assets/
├── Shared/
│   └── Module/
│       ├── Core/
│       │   ├── IModule.cs
│       │   ├── IModuleContext.cs
│       │   ├── ModuleStatus.cs
│       │   ├── LogLevel.cs
│       │   ├── BaseModule.cs
│       │   └── ConfigurableModule.cs
│       ├── Config/
│       │   ├── ModuleConfig.cs
│       │   ├── ModuleVersion.cs
│       │   ├── ModuleSettings.cs
│       │   └── ModulePriority.cs
│       ├── Service/
│       │   ├── IServiceLocator.cs
│       │   └── ServiceLocator.cs
│       ├── Registry/
│       │   ├── ModuleRegistry.cs
│       │   ├── ModuleConfigRepository.cs
│       │   └── ModuleDependencyResolver.cs
│       ├── Manager/
│       │   └── ModuleManager.cs
│       ├── Extension/
│       │   ├── IModuleExtension.cs
│       │   └── DialogueModuleExtension.cs
│       ├── Shared.Module.asmdef
│       └── ModuleInitializer.cs
├── CIVIL-AI-SYSTEM/
│   └── Module/
│       ├── CivilAIModule.cs
│       ├── Civil-AI.Module.asmdef
│       └── [other AI module files]
└── DIALOGUE-SYSTEM/
    └── Module/
        ├── DialogueModule.cs
        └── Dialogue.Module.asmdef
        └── [other dialogue module files]
```

## Core Components

### 1. Module Interfaces
- **IModule**: Base interface for all modules
- **IModuleContext**: Provides module context and service access

### 2. Module Management
- **ModuleRegistry**: Manages registered modules and their lifecycle
- **ModuleManager**: Handles module initialization, shutdown, and updates
- **ModuleDependencyResolver**: Resolves module dependencies automatically

### 3. Service System
- **IServiceLocator**: Service registration and retrieval
- **ServiceLocator**: Static service management with change notifications

### 4. Module Configuration
- **ModuleConfig**: Configuration data for modules
- **ModuleVersion**: Version information
- **ModulePriority**: Module initialization priority

### 5. Base Classes
- **BaseModule**: Abstract base class for modules
- **ConfigurableModule**: Extends BaseModule with configuration support

## Usage

### Creating a New Module

1. Inherit from `ConfigurableModule` or `BaseModule`
2. Implement required methods:
   - `Initialize(IModuleContext context)`
   - `Shutdown()`
   - `OnUpdate(float deltaTime)` and `OnFixedUpdate(float fixedDeltaTime)`
3. Register services through the module context
4. Create module configuration

Example:
```csharp
public class CustomModule : ConfigurableModule
{
    public CustomModule() : base("CustomModule", "Custom Module", "1.0.0") { }
    
    protected override void InitializeInternal(IModuleContext context)
    {
        LoadModuleConfig();
        
        context.Log($"Initializing {ModuleName}", LogLevel.Info);
        
        RegisterService(new CustomService());
    }
    
    protected override void ShutdownInternal()
    {
        context.Log($"Shutting down {ModuleName}", LogLevel.Info);
    }
    
    public override IEnumerable<string> GetRequiredModules()
    {
        return Enumerable.Empty<string>();
    }
}
```

### Using the Module System

1. Place `ModuleInitializer` on a GameObject in your scene
2. Configure the module repository path
3. The system will automatically initialize and manage all modules

### Accessing Modules and Services

```csharp
// Access module manager
var manager = ModuleInitializer.Instance.GetModuleManager();

// Access services
var timeService = manager.GetServiceLocator().GetService<TimeService>();
```

### Module Configuration

Module configurations are stored in JSON files in the specified repository path:
- Each module has its own JSON configuration file
- Configuration includes enabled status, priority, settings, and version information
- Default configurations are created automatically

## Module Dependencies

- **Civil-AI Module**: Independent module for AI behavior systems
- **Dialogue Module**: Independent module for dialogue and conversation systems
- **Shared Module**: Common interfaces and base classes used by both systems

## Extension System

The module system supports extensions through the `IModuleExtension` interface:

```csharp
public class VoiceOverModuleExtension : IModuleExtension
{
    public string ExtensionId => "Dialogue.VoiceOver";
    
    public void Initialize(IModuleContext context)
    {
        context.RegisterService(new VoiceOverService());
    }
    
    public void Shutdown()
    {
    }
}
```

## Key Design Patterns

1. **Service Locator Pattern**: Centralized service access
2. **Dependency Injection**: Modules receive context and dependencies
3. **Registry Pattern**: Module lifecycle management
4. **Observer Pattern**: Service change notifications
5. **Strategy Pattern**: Different module behaviors through interfaces

## Benefits

- **Flexibility**: Easy to add new modules
- **Maintainability**: Clear separation of concerns
- **Extensibility**: Extension points for additional features
- **Testability**: Modules can be tested independently
- **Scalability**: Can grow with project requirements

## Future Enhancements

- Hot reloading of modules
- Visual editor for module dependencies
- Module debugging tools
- Performance profiling
- Version management
- Plugin system
- Module marketplace

## Migration Path

1. Wrap existing services in module implementations
2. Create module configurations
3. Update existing code to use module services
4. Maintain backward compatibility
5. Gradually transition to the new system
