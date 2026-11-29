using System;
using System.IO;

namespace SkEditor.Core.Common;

internal static class AppInfoUtils
{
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
}