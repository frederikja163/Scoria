using Scoria.Rendering;
using Scoria.Styling;

namespace Scoria.Elements;

/// <summary>
/// An element that fills its area with a single character and style.
/// </summary>
public sealed class SolidElement : Element
{
    /// <summary>The style applied to every cell in the element.</summary>
    public Style Style { get; set { field = value; SetNeedsRender(); } }
    /// <summary>The character repeated across the element's area.</summary>
    public char Char { get; set { field = value; SetNeedsRender(); } }

    /// <inheritdoc/>
    protected override void Render(ISurface surface)
    {
        surface.SubSurface(CalculatedLayout).Fill(Char, Style);
        base.Render(surface);
    }
}
