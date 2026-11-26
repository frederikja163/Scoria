using System.Diagnostics;
using Scoria.Layout;

namespace Scoria.Elements;

/// <summary>
/// Specifies the order in which cells are filled when elements are added without an explicit position.
/// </summary>
public enum GridFillMethod
{
    /// <summary>Fills each column top-to-bottom before moving to the next column.</summary>
    ColumnThenRow,
    /// <summary>Fills each row left-to-right before moving to the next row.</summary>
    RowThenColumn,
    /// <summary>Requires every element to be added with an explicit cell position.</summary>
    Explicit,
}

// TODO: Consider endpoints like resize, clear cell, expand element, AddChild(element,4xint) etc.
// There are so many endpoints we can add here, and its mostly just syntactic sugar so its not worth it adding all of them.

/// <summary>
/// Arranges child elements in a grid of cells, with optional gaps between rows and columns.
/// </summary>
public sealed class GridElement : Element
{
    internal sealed class Node : Element
    {
        public new GridElement Parent { get; }
        public Range Columns { get; }
        public Range Rows { get; }
        public Element Element { get; }

        internal Node(GridElement parent, Element element, Range columns, Range rows)
        {
            Parent = parent;
            Columns = columns;
            Rows = rows;
            Element = element;
            AddChild(element);
        }

        protected override bool SupportsChild(Element element) => !GetChildren().Any();

        protected override bool SupportsParent(Element? element) => element is GridElement;

        protected internal override List<LayoutProperty> ResolveAutoLayoutDependencies(LayoutPropertyType type)
        {
            return [new LayoutProperty(type.SameAxisSize(), Parent)];
        }

        protected internal override int ResolveAutoLayout(LayoutPropertyType type, ref ReadOnlySpan<int> dependencies)
        {
            (bool position, Range range, int length, int gap) = type switch
            {
                LayoutPropertyType.X => (true, Columns, Parent.Columns, Parent.ColumnGap),
                LayoutPropertyType.Y => (true, Rows, Parent.Rows, Parent.RowGap),
                LayoutPropertyType.Width => (false, Columns, Parent.Columns, Parent.ColumnGap),
                LayoutPropertyType.Height => (false, Rows, Parent.Rows, Parent.RowGap),
                _ => throw new UnreachableException(),
            };
            (int cellStart, int cellLength) = range.GetOffsetAndLength(length);
            int spacing = (dependencies[0] - (length - 1) * gap) / length;
            dependencies = dependencies[1..];
            return position
                ? cellStart * (spacing + gap)
                : cellLength * spacing + (cellLength - 1) * gap;
        }
    }

    private List<Node>[,] _nodes;
    private readonly Dictionary<Element, Node> _nodeMap = [];

    /// <summary>Initializes a new <see cref="GridElement"/> with the specified number of columns and rows.</summary>
    /// <param name="columns">The number of columns. Values below 1 are treated as 1.</param>
    /// <param name="rows">The number of rows. Values below 1 are treated as 1.</param>
    public GridElement(int columns, int rows)
    {
        Columns = Math.Max(1, columns);
        Rows = Math.Max(1, rows);
        _nodes = new List<Node>[Columns, Rows];
        for (int c = 0; c < Columns; c++)
        {
            for (int r = 0; r < Rows; r++)
            {
                _nodes[c, r] = [];
            }
        }
    }

    /// <summary>Gets the number of columns in the grid.</summary>
    public int Columns { get; private set; }

    /// <summary>Gets the number of rows in the grid.</summary>
    public int Rows { get; private set; }

    /// <summary>Gets or sets how cells are filled when adding elements without an explicit position.</summary>
    public GridFillMethod FillMethod { get; set; } = GridFillMethod.RowThenColumn;

    /// <summary>Gets or sets the horizontal gap in characters between columns.</summary>
    public int ColumnGap
    {
        get;
        set
        {
            field = value;
            SetNeedsCalculateLayout();
        }
    }

    /// <summary>Gets or sets the vertical gap in characters between rows.</summary>
    public int RowGap
    {
        get;
        set
        {
            field = value;
            SetNeedsCalculateLayout();
        }
    }

    /// <summary>Adds an element to the first empty cell according to <see cref="FillMethod"/>.</summary>
    /// <param name="element">The element to add.</param>
    public override void AddChild(Element element)
    {
        List<Node> nodes = FindFirstEmpty(out int col, out int row);
        Node node = new(this, element, new(col, col + 1), new(row, row + 1));
        base.AddChild(node);
        _nodeMap[element] = node;
        nodes.Add(node);
    }

    /// <summary>Adds an element to the cell at the specified column and row.</summary>
    /// <param name="element">The element to add.</param>
    /// <param name="col">The zero-based column index.</param>
    /// <param name="row">The zero-based row index.</param>
    public void AddChild(Element element, int col, int row) => AddChild(element, new Range(col, col + 1), new Range(row, row + 1));

    /// <summary>Adds an element to the cell at the specified column and row indices.</summary>
    /// <param name="element">The element to add.</param>
    /// <param name="col">The column index, supporting <see cref="Index"/> values including <c>^</c>.</param>
    /// <param name="row">The row index, supporting <see cref="Index"/> values including <c>^</c>.</param>
    public void AddChild(Element element, Index col, Index row) => AddChild(element, new Range(col, col.Add(1)), new Range(row, row.Add(1)));

    /// <summary>Adds an element spanning the given column and row ranges.</summary>
    /// <param name="element">The element to add.</param>
    /// <param name="colRange">The range of columns the element spans.</param>
    /// <param name="rowRange">The range of rows the element spans.</param>
    public void AddChild(Element element, Range colRange, Range rowRange)
    {
        (int minCol, int cols) = colRange.GetOffsetAndLength(Columns);
        (int minRow, int rows) = rowRange.GetOffsetAndLength(Rows);

        Node node = new(this, element, colRange, rowRange);
        base.AddChild(node);
        _nodeMap[element] = node;
        for (int c = 0; c < cols; c++)
        {
            for (int r = 0; r < rows; r++)
            {
                List<Node> nodes = _nodes[c + minCol, r + minRow];
                nodes.Add(node);
            }
        }
    }

    /// <summary>Removes an element from the grid.</summary>
    /// <param name="element">The element to remove.</param>
    public override void RemoveChild(Element element)
    {
        Node node = GetNode(element);
        _nodeMap.Remove(element);
        base.RemoveChild(node);

        (int minCol, int cols) = node.Columns.GetOffsetAndLength(Columns);
        (int minRow, int rows) = node.Rows.GetOffsetAndLength(Rows);
        for (int c = 0; c < cols; c++)
        {
            for (int r = 0; r < rows; r++)
            {
                List<Node> nodes = _nodes[c + minCol, r + minRow];
                nodes.Remove(node);
            }
        }
    }

    public void Resize(int cols, int rows)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(cols);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rows);
        // int minCol = Math.Min(cols, Columns);
        // int minRow = Math.Min(rows, Rows);
        // int maxCol = Math.Max(cols, Columns);
        // int maxRow = Math.Max(rows, Rows);

        List<Node>[,] newNodes = new List<Node>[cols, rows];
        for (int c = 0; c < cols; c++)
        {
            for (int r = 0; r < rows; r++)
            {
                newNodes[c, r] = [];
                // // Copy intersecting nodes.
                // if (c < minCol && r < minRow)
                // {
                //     _nodes[c, r] = newNodes[c, r];
                //     continue;
                // }
                // // Create new empty nodes in new area.
                // if (c >= Columns || r >= Rows)
                // {
                //     _nodes[c, r] = [];
                //     continue;
                // }
                // // Re-size elements extending outside new area.
                // if (c > cols)
                // {
                //     foreach (Node node in _nodes[c, r])
                //     {
                //         Range range = node.Columns;
                //         node.Columns = ResizeRange(range, Columns, cols);
                //     }
                // }
                // if (r > rows)
                // {
                //     foreach (Node node in _nodes[c, r])
                //     {
                //         Range range = node.Rows;
                //         node.Rows = ResizeRange(range, Rows, rows);
                //     }
                // }
            }
        }


        int oldCols = Columns;
        int oldRows = Rows;
        Columns = cols;
        Rows = rows;
        _nodes = newNodes;
        foreach ((Element element, Node node) in _nodeMap)
        {
            Range newCols = ResizeRange(node.Columns, oldCols, Columns);
            Range newRows = ResizeRange(node.Rows, oldRows, Rows);
            node.RemoveChild(element);
            AddChild(element, newCols, newRows);
            base.RemoveChild(node);
        }

        SetNeedsRender();

        Range ResizeRange(Range range, int oldSize, int newSize)
        {
            Index start = range.Start.Add(newSize - oldSize);
            Index end = range.End.Add(newSize - oldSize);
            return new Range(start, end);
        }
    }

    private Node GetNode(Element element)
    {
        return _nodeMap.GetValueOrDefault(element) ?? throw new Exception($"{element} is not part of the grid {this}");
    }

    private List<Node> FindFirstEmpty(out int col, out int row)
    {
        switch (FillMethod)
        {
            case GridFillMethod.Explicit:
                throw new InvalidOperationException($"Cannot call the overload {nameof(AddChild)}({nameof(Element)}) on a {nameof(GridElement)} with {nameof(FillMethod)} = {GridFillMethod.Explicit}");
            case GridFillMethod.RowThenColumn:
                for (row = 0; row < Rows; row++)
                {
                    for (col = 0; col < Columns; col++)
                    {
                        if (_nodes[col, row].Count != 0)
                            continue;
                        return _nodes[col, row];
                    }
                }
                break;
            case GridFillMethod.ColumnThenRow:
                for (col = 0; col < Columns; col++)
                {
                    for (row = 0; row < Rows; row++)
                    {
                        if (_nodes[col, row].Count != 0)
                            continue;
                        return _nodes[col, row];
                    }
                }
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(FillMethod));
        }
        col = row = 0;
        return []; // TODO: Resize instead.
    }
}
