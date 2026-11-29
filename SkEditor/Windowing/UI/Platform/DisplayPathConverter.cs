using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Text;
using SkEditor.Core.Common;

namespace SkEditor.Windowing.UI.Platform;

public static partial class DisplayPathConverter
{
    private static readonly bool IsFlatpak = AppInfoUtils.DetermineIfFlatpak();
    
    [return: NotNullIfNotNull(nameof(path))]
    public static string? GetDisplayPath(string? path)
    {
        if (!IsFlatpak || string.IsNullOrEmpty(path))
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