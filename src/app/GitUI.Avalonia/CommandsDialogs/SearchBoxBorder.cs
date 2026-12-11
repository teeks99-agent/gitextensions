namespace GitUI.CommandsDialogs;

/// <summary>
///  The border of the search box of a <see cref="SearchControl{T}"/>. The names and values are
///  those of the WinForms border styles.
/// </summary>
public enum SearchBoxBorder
{
    /// <summary>No border.</summary>
    None = 0,

    /// <summary>A one-pixel border in the colors that the search control sets.</summary>
    FixedSingle = 1,

    /// <summary>The border of the text box.</summary>
    Fixed3D = 2,
}
