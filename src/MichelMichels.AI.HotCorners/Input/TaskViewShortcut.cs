using System.ComponentModel;
using System.Runtime.InteropServices;
using MichelMichels.AI.HotCorners.Interop;

namespace MichelMichels.AI.HotCorners.Input;

/// <summary>
/// Sends the Win + Tab keyboard shortcut, which opens (or closes) Task View.
/// </summary>
public static class TaskViewShortcut
{
    public static void Send()
    {
        NativeMethods.INPUT[] inputs =
        [
            CreateKeyInput(NativeMethods.VK_LWIN, NativeMethods.KEYEVENTF_EXTENDEDKEY),
            CreateKeyInput(NativeMethods.VK_TAB, 0),
            CreateKeyInput(NativeMethods.VK_TAB, NativeMethods.KEYEVENTF_KEYUP),
            CreateKeyInput(NativeMethods.VK_LWIN, NativeMethods.KEYEVENTF_EXTENDEDKEY | NativeMethods.KEYEVENTF_KEYUP),
        ];

        uint sentCount = NativeMethods.SendInput((uint)inputs.Length, inputs, Marshal.SizeOf<NativeMethods.INPUT>());
        if (sentCount != inputs.Length)
            throw new Win32Exception(Marshal.GetLastWin32Error());
    }

    private static NativeMethods.INPUT CreateKeyInput(ushort virtualKey, uint flags)
    {
        return new NativeMethods.INPUT
        {
            type = NativeMethods.INPUT_KEYBOARD,
            U = new NativeMethods.InputUnion
            {
                ki = new NativeMethods.KEYBDINPUT
                {
                    wVk = virtualKey,
                    dwFlags = flags,
                },
            },
        };
    }
}
