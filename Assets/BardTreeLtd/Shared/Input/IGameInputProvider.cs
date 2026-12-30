using System;
using UnityEngine;

namespace BardTreeLtd.Shared.Input
{
    public enum InputDeviceMode
    {
        KeyboardMouse,
        Gamepad
    }

    public interface IGameInputProvider
    {
        InputDeviceMode ActiveDeviceMode { get; }
        event Action<InputDeviceMode> OnDeviceModeChanged;

        bool WasPressed(string actionName);
        Vector2 ReadLookDelta();
        string GetDisplayLabel(string actionName);

        void Enable();
        void Disable();
    }
}
