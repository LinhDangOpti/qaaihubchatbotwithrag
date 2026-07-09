namespace EPiBootstrapArea.Models.Styles;

public interface ISelfStyle
{
    public bool IsAbsolute { get; }
    public int? StyleTop { get; set; }
    public int? StyleLeft { get; set; }
    public int? StyleRight { get; set; }
    public int? StyleWidth { get; set; }
    public string StyleAnimation { get; set; }

}

public interface IContainerStyle
{
    public string StyleBackgroundColor { get; set; }
    public string StyleTextColor { get; set; }
    public string StyleVerticalAlignItems { get; set; }
    public string StyleHorizontalJustifyContent { get; set; }
    public bool IsFullWidth { get; set; }
}