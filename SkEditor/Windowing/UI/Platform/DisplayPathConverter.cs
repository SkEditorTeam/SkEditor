using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace SkEditor.Windowing.UI.Platform;

public static partial class DisplayPathConverter
{
    public static string GetDisplayPath(string path)
    {
        if (!OperatingSystem.IsLinux() || !File.Exists("/.flatpak-info"))
        {
            return path;
        }

        nint size = GetXattr(path, "user.document-portal.host-path", null, 0);
        if (size <= 0)
        {
            return path;
        }

        byte[] buf = new byte[size];
        nint read = GetXattr(path, "user.document-portal.host-path", buf, (nuint)buf.Length);
        return read > 0 ? Encoding.UTF8.GetString(buf, 0, (int)read).TrimEnd('\0') : path;
    }

    [LibraryImport("libc", EntryPoint = "getxattr", SetLastError = true, StringMarshalling = StringMarshalling.Utf8)]
    private static partial nint GetXattr(string path, string name, [Out] byte[]? value, nuint size);
}