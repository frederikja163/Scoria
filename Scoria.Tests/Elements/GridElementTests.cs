using NUnit.Framework;
using Scoria.Elements;
using Scoria.Layout;

namespace Scoria.Tests.Elements;

[TestFixture]
public class GridElementTests
{
    [Test]
    public void Cells_WithColumnGap_AreSpacedAndSized()
    {
        GridElement grid = CreateGrid(2, 1, 80, 10, columnGap: 2);
        grid.AddChild(new SolidElement(), 0, 0);
        grid.AddChild(new SolidElement(), 1, 0);

        LayoutSolver.Solve(grid, includeSelf: true);

        Element first = grid.GetChild(0);
        Element second = grid.GetChild(1);
        Assert.Multiple(() =>
        {
            Assert.That(first.CalculatedLayout.X, Is.EqualTo(0));
            Assert.That(first.CalculatedLayout.Width, Is.EqualTo(39));
            Assert.That(second.CalculatedLayout.X, Is.EqualTo(41));
            Assert.That(second.CalculatedLayout.Width, Is.EqualTo(39));
        });
    }

    [Test]
    public void Cells_WithRowGap_AreSpacedVertically()
    {
        GridElement grid = CreateGrid(1, 2, 10, 21, rowGap: 1);
        grid.AddChild(new SolidElement(), 0, 0);
        grid.AddChild(new SolidElement(), 0, 1);

        LayoutSolver.Solve(grid, includeSelf: true);

        Element first = grid.GetChild(0);
        Element second = grid.GetChild(1);
        Assert.Multiple(() =>
        {
            Assert.That(first.CalculatedLayout.Y, Is.EqualTo(0));
            Assert.That(first.CalculatedLayout.Height, Is.EqualTo(10));
            Assert.That(second.CalculatedLayout.Y, Is.EqualTo(11));
            Assert.That(second.CalculatedLayout.Height, Is.EqualTo(10));
        });
    }

    [Test]
    public void Cell_SpanningColumns_IncludesInternalGap()
    {
        GridElement grid = CreateGrid(3, 1, 64, 10, columnGap: 2);
        grid.AddChild(new SolidElement(), new Range(0, 2), new Range(0, 1));

        LayoutSolver.Solve(grid, includeSelf: true);

        Element cell = grid.GetChild(0);
        Assert.Multiple(() =>
        {
            Assert.That(cell.CalculatedLayout.X, Is.EqualTo(0));
            Assert.That(cell.CalculatedLayout.Width, Is.EqualTo(42));
        });
    }

    [Test]
    public void Cells_WithoutGap_FillTheAxisExactly()
    {
        GridElement grid = CreateGrid(2, 1, 80, 10);
        grid.AddChild(new SolidElement(), 0, 0);
        grid.AddChild(new SolidElement(), 1, 0);

        LayoutSolver.Solve(grid, includeSelf: true);

        Element first = grid.GetChild(0);
        Element second = grid.GetChild(1);
        Assert.Multiple(() =>
        {
            Assert.That(first.CalculatedLayout.X, Is.EqualTo(0));
            Assert.That(first.CalculatedLayout.Width, Is.EqualTo(40));
            Assert.That(second.CalculatedLayout.X, Is.EqualTo(40));
            Assert.That(second.CalculatedLayout.Width, Is.EqualTo(40));
        });
    }

    private static GridElement CreateGrid(int columns, int rows, int width, int height, int columnGap = 0, int rowGap = 0)
    {
        GridElement grid = new(columns, rows) { ColumnGap = columnGap, RowGap = rowGap };
        grid.X = Pos.Abs(0);
        grid.Y = Pos.Abs(0);
        grid.Width = Size.Abs(width);
        grid.Height = Size.Abs(height);
        return grid;
    }
}
