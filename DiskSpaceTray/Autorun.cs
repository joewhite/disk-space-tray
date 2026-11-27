using System.IO;
using Microsoft.Win32;

namespace DiskSpaceTray;

// Autorun via the current user's Run registry key. Every copy of the app uses the same value name,
// so there is at most one entry: registering this copy replaces whichever one was there before.
static class Autorun
{
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string ValueName = "DiskSpaceTray";

    // Points the autorun entry at this copy of the app, writing only if it doesn't already.
    public static void Register()
    {
        try
        {
            // Not Environment.ProcessPath, which is dotnet.exe under "dotnet DiskSpaceTray.dll".
            var exe = Path.Combine(AppContext.BaseDirectory, "DiskSpaceTray.exe");
            if (!File.Exists(exe)) return;
            var command = $"\"{exe}\"";

            using var key = Registry.CurrentUser.CreateSubKey(RunKey);
            if (!string.Equals(key.GetValue(ValueName) as string, command, StringComparison.OrdinalIgnoreCase))
                key.SetValue(ValueName, command);
        }
        catch { /* autorun is best-effort; the tray icon works without it */ }
    }
}
