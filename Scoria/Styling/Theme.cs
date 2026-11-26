using Scoria.Rendering;

namespace Scoria.Styling;

/// <summary>
/// Defines the visual appearance of surfaces and windows, including border, title, and background styles.
/// </summary>
public sealed class Theme : ThemeBase<Theme>
{
    /// <summary>Gets or sets the theme used by default for new surfaces and windows.</summary>
    public static Theme Default { get; set; } = new Theme();

    private Theme() { }
    private Theme(Theme original) : base(original) { }

    /// <inheritdoc/>
    public override Theme Clone()
    {
        return new Theme(this);
    }

    private readonly BorderTheme _border = new BorderTheme();
    /// <summary>Gets or sets the border theme used to draw window and panel borders.</summary>
    public BorderTheme Border { get => Get(_border.Clone, addIfNotFound: true); set => Set(value.Clone()); }

    /// <summary>Gets or sets the style used to fill the window background.</summary>
    public Color BackgroundColor { get => Get(Color.Black); set => Set(value); }
}

/// <summary>Defines the appearance of borders, including their style and title.</summary>
public sealed class BorderTheme : ThemeBase<BorderTheme>
{
    internal BorderTheme() { }
    private BorderTheme(BorderTheme original) : base(original) { }

    /// <summary>Gets or sets the resolver that draws border glyphs.</summary>
    public IBorderResolver Resolver { get => Get(Borders.Instance); set => Set(value); }

    /// <summary>Gets or sets the style used to draw window and panel borders.</summary>
    public Style Style { get => Get(new Style(Color.White)); set => Set(value); }
    /// <summary>Gets or sets the style used to draw border titles.</summary>
    public Style TitleStyle { get => Get(new Style(Color.White)); set => Set(value); }

    /// <inheritdoc/>
    public override BorderTheme Clone()
    {
        return new BorderTheme(this);
    }
}
