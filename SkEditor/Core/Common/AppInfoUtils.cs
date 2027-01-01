using System;
using System.IO;
using System.Runtime.InteropServices;

namespace SkEditor.Core.Common;

internal static partial class AppInfoUtils
{
    [LibraryImport("kernel32.dll", EntryPoint = "GetCurrentPackageFullName")]
    private static partial int GetCurrentPackageFullName(ref uint length, IntPtr name);

    public static bool DetermineIfInstalled()
    {
        if (!OperatingSystem.IsWindows())
        {
            return false;
        }

        if (Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Notro\SkEditor", "Installed", null) is 1)
        {
            return true;
        }

        string baseDir = AppContext.BaseDirectory;
        string programFiles = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles);
        string programFilesX86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
        string localPrograms = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Programs");

        return baseDir.StartsWith(programFiles, StringComparison.OrdinalIgnoreCase)
               || baseDir.StartsWith(programFilesX86, StringComparison.OrdinalIgnoreCase)
               || baseDir.StartsWith(localPrograms, StringComparison.OrdinalIgnoreCase);
    }

    public static bool DetermineIfFlatpak()
    {
        return OperatingSystem.IsLinux() && File.Exists("/.flatpak-info");
    }

    public static bool DetermineIfMsix()
    {
        if (!OperatingSystem.IsWindows()) return false;

        uint len = 0;
        const int errorInsufficientBuffer = 122;
        return GetCurrentPackageFullName(ref len, IntPtr.Zero) == errorInsufficientBuffer;
    }
}