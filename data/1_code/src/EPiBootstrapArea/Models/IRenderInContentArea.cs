namespace EPiBootstrapArea.Models;

/// <summary>
/// check if a block inside a content area should render or not
/// </summary>
public interface IRenderInContentArea
{
    /// <summary>
    /// true if block can be rendered in content area, otherwise
    /// </summary>
    public bool ShouldRender { get; }
}