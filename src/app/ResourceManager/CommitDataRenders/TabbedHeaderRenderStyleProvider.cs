namespace ResourceManager.CommitDataRenders;

/// <summary>
/// Renders commit information with data columns aligned with tabs.
/// </summary>
public sealed class TabbedHeaderRenderStyleProvider : IHeaderRenderStyleProvider
{
    public int GetMaxWidth() => 16;
}
