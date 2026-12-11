namespace GitExtUtils.GitUI.Theming;

/// <summary>
///  Whether the application shows light or dark colors. With the "Windows app color mode" theme
///  it follows the desktop, and <see cref="ThemeId.ColorModeThemeId"/> is the built-in theme
///  that matches it.
/// </summary>
public static class ApplicationColorMode
{
    /// <summary>
    ///  Gets or sets the color mode that the application shows. The application sets it at
    ///  startup and when its theme variant changes; until then it is
    ///  <see cref="SystemColorMode.Classic"/> (light).
    /// </summary>
    public static SystemColorMode Current { get; set; }
}
