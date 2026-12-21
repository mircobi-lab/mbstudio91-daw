// SPDX-License-Identifier: AGPL-3.0-only
// Copyright (c) 2026 Egor Khindikaynen (Nota). See LICENSES/ for license terms.
//
// Single source of truth for Nota's per-user data directory, shared by the
// settings, recovery and logging services. Pushed to native at startup via
// Engine.SetDataDirectory (nota_set_data_dir); the engine itself never infers
// platform paths — besides this value only NOTA_DATA_DIR (tests) is honoured.
// Platform conventions:
//   macOS   -> ~/Library/Application Support/MBStudio91 DAW   (MBStudio91: apart from Nota)
//   Windows -> %APPDATA%\MBStudio91 DAW             (Roaming AppData, MBStudio91)
//   Linux   -> $XDG_CONFIG_HOME/mbstudio91-daw or ~/.config/mbstudio91-daw (MBStudio91)

namespace Nota.Infrastructure;

public static class NotaPaths
{
    /// <summary>The per-user Nota data root, created if missing.</summary>
    public static string DataDir { get; } = ResolveDataDir();

    /// <summary>User home directory.</summary>
    public static string Home => Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

    /// <summary>Ensures and returns a subfolder of <see cref="DataDir"/> (e.g. "logs", "presets").</summary>
    public static string SubDir(string name)
    {
        var dir = Path.Combine(DataDir, name);
        try { Directory.CreateDirectory(dir); } catch { /* best-effort */ }
        return dir;
    }

    private static string ResolveDataDir()
    {
        string root;
        // NOTA_DATA_DIR (tests) relocates the data root; the native plugin host honours it too.
        if (Environment.GetEnvironmentVariable("NOTA_DATA_DIR") is { Length: > 0 } over)
            root = over;
        else if (OperatingSystem.IsWindows())
        {
            // %APPDATA% == Roaming AppData; on Windows SpecialFolder.ApplicationData maps here.
            root = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), Nota.Application.Brand.DataFolder);   // MBStudio91
        }
        else if (OperatingSystem.IsMacOS())
        {
            // Preserve the exact mac-only path so existing installs keep their data.
            root = Path.Combine(Home, "Library", "Application Support", Nota.Application.Brand.DataFolder);   // MBStudio91
        }
        else
        {
            var xdg = Environment.GetEnvironmentVariable("XDG_CONFIG_HOME");
            var baseDir = string.IsNullOrEmpty(xdg) ? Path.Combine(Home, ".config") : xdg;
            root = Path.Combine(baseDir, Nota.Application.Brand.DataFolderLinux);   // MBStudio91
        }

        try { Directory.CreateDirectory(root); } catch { /* best-effort */ }
        return root;
    }
}
