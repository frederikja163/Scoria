using Scoria.Elements;
using Scoria.Layout;
using Scoria.Styling;
using Scoria.Rendering;

/// <summary>
/// Pads a single child element with a colored margin between its outer and inner bounds.
/// </summary>
public sealed class InsetElement : Element
{
    private sealed class Node : Element
    {
        private readonly InsetElement _element;
        public Node(InsetElement element)
        {
            _element = element;
            XDefault = Pos.Begin();
            YDefault = Pos.Begin();
            WidthDefault = Size.Fill();
            HeightDefault = Size.Fill();
        }

        protected internal override int ResolveAutoLayout(LayoutPropertyType type, ref ReadOnlySpan<int> dependencies)
        {
            int auto = base.ResolveAutoLayout(type, ref dependencies);
            return type switch
            {
                LayoutPropertyType.X => auto + _element.LeftInset,
                LayoutPropertyType.Y => auto + _element.TopInset,
                LayoutPropertyType.Width => auto - _element.LeftInset - _element.RightInset,
                LayoutPropertyType.Height => auto - _element.TopInset - _element.BottomInset,
                _ => auto,
            };
        }

        protected override bool SupportsParent(Element? parent)
        {
            return parent is InsetElement;
        }

        protected override void Render(ISurface surface)
        {
            surface.SubSurface(CalculatedLayout).Fill(_element.InnerColor, _element.InnerAlpha);
            base.Render(surface);
        }
    }
    private readonly Node _node;

    /// <summary>Initializes a new <see cref="InsetElement"/> with no inset.</summary>
    public InsetElement()
    {
        _node = new(this);
        base.AddChild(_node);
    }

    /// <summary>Initializes a new <see cref="InsetElement"/> with the same inset on all four sides.</summary>
    /// <param name="inset">The inset in characters applied to the left, right, top, and bottom.</param>
    public InsetElement(int inset) : this(inset, inset) { }

    /// <summary>Initializes a new <see cref="InsetElement"/> with the specified horizontal and vertical insets.</summary>
    /// <param name="xInset">The horizontal inset in characters applied to the left and right.</param>
    /// <param name="yInset">The vertical inset in characters applied to the top and bottom.</param>
    public InsetElement(int xInset, int yInset) : this(xInset, yInset, xInset, yInset) { }

    /// <summary>Initializes a new <see cref="InsetElement"/> with the specified inset on each side.</summary>
    /// <param name="rightInset">The right inset in characters.</param>
    /// <param name="bottomInset">The bottom inset in characters.</param>
    /// <param name="leftInset">The left inset in characters.</param>
    /// <param name="topInset">The top inset in characters.</param>
    public InsetElement(int rightInset, int bottomInset, int leftInset, int topInset) : this()
    {
        RightInset = rightInset;
        BottomInset = bottomInset;
        LeftInset = leftInset;
        TopInset = topInset;
    }

    /// <summary>Gets or sets the color used to fill the outer margin area.</summary>
    public Color OuterColor { get; set { field = value; SetNeedsRender(); } }
    /// <summary>Gets or sets the color used to fill the inner area behind the child.</summary>
    public Color InnerColor { get; set { field = value; SetNeedsRender(); } }
    /// <summary>Gets or sets the opacity (0-255) of the outer margin fill.</summary>
    public byte OuterAlpha { get; set { field = value; SetNeedsRender(); } } = Style.MaxAlpha;
    /// <summary>Gets or sets the opacity (0-255) of the inner area fill.</summary>
    public byte InnerAlpha { get; set { field = value; SetNeedsRender(); } } = Style.MaxAlpha;

    /// <summary>Gets or sets the left inset in characters.</summary>
    public int LeftInset
    {
        get; set { field = value; SetNeedsCalculateLayout(); }
    }
    /// <summary>Gets or sets the right inset in characters.</summary>
    public int RightInset
    {
        get; set { field = value; SetNeedsCalculateLayout(); }
    }
    /// <summary>Gets or sets the top inset in characters.</summary>
    public int TopInset
    {
        get; set { field = value; SetNeedsCalculateLayout(); }
    }
    /// <summary>Gets or sets the bottom inset in characters.</summary>
    public int BottomInset
    {
        get; set { field = value; SetNeedsCalculateLayout(); }
    }

    /// <inheritdoc/>
    public override void AddChild(Element element)
    {
        _node.AddChild(element);
    }

    /// <inheritdoc/>
    protected override void Render(ISurface surface)
    {
        surface.SubSurface(CalculatedLayout).Fill(OuterColor, OuterAlpha);
        base.Render(surface);
    }
}
