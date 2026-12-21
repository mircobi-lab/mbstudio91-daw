// SPDX-License-Identifier: AGPL-3.0-only
// Copyright (c) 2026 Egor Khindikaynen (Nota). See LICENSES/ for license terms.
// Modified 2026 by Mirco Baiocco (MBStudio91): this file is new in MBStudio91 DAW.
//
// MBStudio91 DAW is a modified version of Nota (github.com/nota-daw/nota). The name the
// user sees lives here, so a merge from upstream touches one file for the brand.
// Built-in device names ("Nota Mosaic", "Nota Synth"…) are left as they are: projects
// save them by name, and renaming them would break files made with Nota.

using System.Text.RegularExpressions;

namespace Nota.Application;

public static partial class Brand
{
    /// <summary>The app's name in windows, menus and texts.</summary>
    public const string Name = "MBStudio91 DAW";

    /// <summary>The name in file names (installers, disk images): no spaces.</summary>
    public const string FileStem = "MBStudio91-DAW";

    /// <summary>The GitHub repository releases and updates come from.</summary>
    public const string Repository = "mircobi-lab/mbstudio91-daw";

    /// <summary>Folder for settings, presets and themes on macOS and Windows, apart from Nota's.</summary>
    public const string DataFolder = "MBStudio91 DAW";

    /// <summary>The same folder on Linux (lower case, no spaces).</summary>
    public const string DataFolderLinux = "mbstudio91-daw";

    /// <summary>The upstream project this build is based on, credited in About.</summary>
    public const string BasedOn = "Nota (github.com/nota-daw/nota), AGPL-3.0";

    // "Nota" as the app's name: a whole word, case-sensitive (".nota" files and "nota-daw"
    // stay), and not the first word of a device or product name ("Nota Mosaic"), apart from
    // "Nota CPU", which is the app's own meter.
    [GeneratedRegex(@"\bNota\b(?!-)(?! (?!CPU\b)[A-Z])")]
    private static partial Regex AppWord();

    /// <summary>The text with the app's name in place of "Nota".</summary>
    public static string Apply(string text) =>
        string.IsNullOrEmpty(text) || !text.Contains("Nota", StringComparison.Ordinal)
            ? text
            : AppWord().Replace(text, Name);

    /// <summary>True when an English text names the app (after <see cref="Apply"/>), so its
    /// translation is branded too. Translations are only rewritten where English names the app:
    /// in Italian "Nota" is also an ordinary word ("note").</summary>
    public static bool NamesApp(string englishBranded) =>
        englishBranded.Contains(Name, StringComparison.Ordinal);
}
