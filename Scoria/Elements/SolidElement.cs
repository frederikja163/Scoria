using Scoria.Rendering;
using Scoria.Styling;

namespace Scoria.Elements;

public sealed class SolidElement : Element
{
    public Style Style { get; set { field = value; SetNeedsRender(); } }
    public char Char { get; set { field = value; SetNeedsRender(); } }

    protected override void Render(ISurface surface)
    {
        surface.SubSurface(CalculatedLayout).Fill(Char, Style);
        base.Render(surface);
    }
}
