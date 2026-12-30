using System;
using System.Collections.Generic;

namespace BardTreeLtd.Shared.Module
{
    public interface IModuleExtension
    {
        string ExtensionId { get; }
        void Initialize(IModuleContext context);
        void Shutdown();
    }
}