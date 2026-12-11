using System.Globalization;
using Avalonia;
using Avalonia.Media;
using GitCommands;
using GitExtensions.Extensibility;
using GitExtensions.Platform;

namespace GitUI.Compat;

/// <summary>
///  Bridges the point-based Git Extensions font settings to Avalonia typography resources.
/// </summary>
public static class AvaloniaFontSettings
{
    private const double DeviceIndependentPixelsPerPoint = 96d / 72d;
    private const float DefaultUiFontSizeInPoints = 9F;
    private const string WinFormsDefaultMonospaceFontName = "Consolas";

    /// <summary>Replaces the Windows design-time monospace defaults before any view is created.</summary>
    public static void InstallPlatformDefaults(Application application)
    {
        if (AppPlatform.IsWindows)
        {
            return;
        }

        FontFamily fontFamily = new(GetPlatformMonospaceFontName());
        application.Resources["GitExtensionsFixedWidthFontFamily"] = fontFamily;
        application.Resources["GitExtensionsMonospaceFontFamily"] = fontFamily;
        application.Resources["GitExtensionsGenericMonospaceFontFamily"] = fontFamily;
    }

    /// <summary>
    ///  Makes the platform's default font family the default font of <see cref="AppSettings"/>
    ///  before it reads the font settings.
    /// </summary>
    public static void InstallSystemDefaults()
    {
        AppSettings.DefaultFont = new FontDescription(FontManager.Current.DefaultFontFamily.Name, DefaultUiFontSizeInPoints);
    }

    /// <summary>Publishes the loaded application fonts to the shared Avalonia styles.</summary>
    public static void ApplyAppSettings()
    {
        Application application = Application.Current
            ?? throw new InvalidOperationException("The Avalonia application was not created.");

        WinFormsGraphicsTextMeasurer.ClearCache();
        ApplyFont(application, "GitExtensionsUi", AppSettings.Font);
        ApplyFont(application, "GitExtensionsCommit", AppSettings.CommitFont);
        ApplyFont(application, "GitExtensionsFixedWidth", AppSettings.FixedWidthFont);
        ApplyFont(application, "GitExtensionsMonospace", AppSettings.MonospaceFont);
    }

    private static void ApplyFont(Application application, string resourcePrefix, FontDescription font)
    {
        application.Resources[$"{resourcePrefix}FontFamily"] = IsMonospaceResource(resourcePrefix)
            ? GetMonospaceFontFamily(font.Name)
            : new FontFamily(font.Name);
        application.Resources[$"{resourcePrefix}FontSize"] = font.Size * DeviceIndependentPixelsPerPoint;
        application.Resources[$"{resourcePrefix}FontStyle"] = font.Italic ? FontStyle.Italic : FontStyle.Normal;
        application.Resources[$"{resourcePrefix}FontWeight"] = font.Bold ? FontWeight.Bold : FontWeight.Normal;
    }

    private static bool IsMonospaceResource(string resourcePrefix)
        => resourcePrefix is "GitExtensionsFixedWidth" or "GitExtensionsMonospace";

    internal static FontFamily GetMonospaceFontFamily(string fontName)
        => new(!AppPlatform.IsWindows && string.Equals(fontName, WinFormsDefaultMonospaceFontName, StringComparison.OrdinalIgnoreCase)
            ? GetPlatformMonospaceFontName()
            : fontName);

    internal static double ToDeviceIndependentPixels(float points)
        => points * DeviceIndependentPixelsPerPoint;

    internal static float ToPoints(double deviceIndependentPixels)
        => (float)(deviceIndependentPixels / DeviceIndependentPixelsPerPoint);

    /// <summary>
    ///  Creates a function that measures how wide text is in <paramref name="font"/>, in whole pixels.
    /// </summary>
    internal static Func<string, float> CreateWidthMeasurer(FontDescription font)
    {
        Typeface typeface = new(
            font.Name,
            font.Italic ? FontStyle.Italic : FontStyle.Normal,
            font.Bold ? FontWeight.Bold : FontWeight.Normal);
        double fontSize = ToDeviceIndependentPixels(font.Size);
        return text => text.Length == 0
            ? 0
            : (float)Math.Ceiling(new FormattedText(
                text,
                CultureInfo.CurrentUICulture,
                FlowDirection.LeftToRight,
                typeface,
                fontSize,
                foreground: null).WidthIncludingTrailingWhitespace);
    }

    private static string GetPlatformMonospaceFontName()
        => AppPlatform.IsMacOS ? "Menlo" : "DejaVu Sans Mono";
}
