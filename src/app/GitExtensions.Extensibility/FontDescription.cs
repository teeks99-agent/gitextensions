namespace GitExtensions.Extensibility;

/// <summary>
///  A font as the settings describe it, for the UI to draw text with.
/// </summary>
/// <param name="Name">The name of the font family.</param>
/// <param name="Size">The size in points.</param>
/// <param name="Bold">Whether the text is bold.</param>
/// <param name="Italic">Whether the text is italic.</param>
public sealed record FontDescription(string Name, float Size, bool Bold = false, bool Italic = false);
