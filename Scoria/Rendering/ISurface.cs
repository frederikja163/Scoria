using Scoria.Layout;
using Scoria.Styling;

namespace Scoria.Rendering;

/// <summary>
/// Defines the contract for a rectangular grid of characters each with an associated <see cref="Style"/>.
/// </summary>
public interface ISurface
{
    /// <summary>Gets the width of the surface in character cells.</summary>
    public int Width { get; }
    /// <summary>Gets the height of the surface in character cells.</summary>
    public int Height { get; }

    /// <summary>Gets the theme associated with this surface, used by drawing helpers such as <see cref="Borders"/>.</summary>
    public Theme Theme { get; }

    /// <summary>Writes a single character at the specified position with the given style.
    /// If the style's <see cref="Style.Alpha"/> is less than 255, the background color is alpha-blended with the existing cell.</summary>
    /// <param name="c">The character to write.</param>
    /// <param name="x">The X coordinate of the cell.</param>
    /// <param name="y">The Y coordinate of the cell.</param>
    /// <param name="style">The style to apply to the cell.</param>
    public void Write(char c, int x, int y, Style style);

    /// <summary>Gets the character at the specified position.</summary>
    /// <param name="x">The X coordinate of the cell.</param>
    /// <param name="y">The Y coordinate of the cell.</param>
    /// <returns>The character at the specified position.</returns>
    public char GetChar(int x, int y);

    /// <summary>Gets the style at the specified position.</summary>
    /// <param name="x">The X coordinate of the cell.</param>
    /// <param name="y">The Y coordinate of the cell.</param>
    /// <returns>The style at the specified position.</returns>
    public Style GetStyle(int x, int y);
}

/// <summary>
/// Provides extension methods for <see cref="ISurface"/>.
/// </summary>
public static class SurfaceExtensions
{
    /// <summary>Creates a <see cref="Scoria.Rendering.SubSurface"/> view into the region described by a <see cref="CalculatedLayout"/>.</summary>
    /// <param name="surface">The parent surface.</param>
    /// <param name="layout">The position and size of the sub-surface within the parent.</param>
    /// <param name="theme">The theme for the sub-surface. Defaults to the parent's theme.</param>
    /// <returns>A <see cref="Scoria.Rendering.SubSurface"/> that maps to the specified region of the parent surface.</returns>
    public static SubSurface SubSurface(this ISurface surface, CalculatedLayout layout, Theme? theme = null)
    {
        return SubSurface(surface, layout.X, layout.Y, layout.Width, layout.Height, theme ?? surface.Theme);
    }

    /// <summary>Creates a <see cref="Scoria.Rendering.SubSurface"/> view into a rectangular region of this surface.</summary>
    /// <param name="surface">The parent surface.</param>
    /// <param name="offsetX">The X offset of the sub-surface within the parent.</param>
    /// <param name="offsetY">The Y offset of the sub-surface within the parent.</param>
    /// <param name="width">The width of the sub-surface in character cells.</param>
    /// <param name="height">The height of the sub-surface in character cells.</param>
    /// <param name="theme">The theme for the sub-surface. Defaults to the parent's theme.</param>
    /// <returns>A <see cref="Scoria.Rendering.SubSurface"/> that maps to the specified region of the parent surface.</returns>
    public static SubSurface SubSurface(this ISurface surface, int offsetX, int offsetY, int width, int height, Theme? theme = null)
    {
        return new SubSurface(surface, offsetX, offsetY, width, height, theme ?? surface.Theme);
    }

    /// <summary>Creates a <see cref="Scoria.Rendering.SubSurface"/> view into a region of this surface specified by <see cref="Range"/> values.</summary>
    /// <param name="surface">The parent surface.</param>
    /// <param name="x">The range of columns to include.</param>
    /// <param name="y">The range of rows to include.</param>
    /// <param name="theme">The theme for the sub-surface. Defaults to the parent's theme.</param>
    /// <returns>A <see cref="Scoria.Rendering.SubSurface"/> that maps to the specified range of the parent surface.</returns>
    public static SubSurface SubSurface(this ISurface surface, Range x, Range y, Theme? theme = null)
    {
        (int offsetX, int width) = x.GetOffsetAndLength(surface.Width);
        (int offsetY, int height) = y.GetOffsetAndLength(surface.Height);
        return new SubSurface(surface, offsetX, offsetY, width, height, theme ?? surface.Theme);
    }

    /// <summary>Fills a rectangular region of the surface with the specified character and style.</summary>
    /// <param name="surface">The surface to fill.</param>
    /// <param name="c">The character to fill with.</param>
    /// <param name="style">The style to apply to every cell in the region.</param>
    public static void Fill(this ISurface surface, char c, Style style)
    {
        for (int x = 0; x < surface.Width; x++)
        {
            for (int y = 0; y < surface.Height; y++)
            {
                surface.Write(c, x, y, style);
            }
        }
    }
    /// <summary>Fills the entire surface with the specified character, colors, and style attributes.</summary>
    /// <param name="surface">The surface to fill.</param>
    /// <param name="c">The character to fill with.</param>
    /// <param name="foreground">The foreground color applied to every cell.</param>
    /// <param name="background">The background color applied to every cell.</param>
    /// <param name="alpha">The opacity (0-255) of the background color.</param>
    /// <param name="styleAttributes">Text style attributes applied to every cell.</param>
    public static void Fill(this ISurface surface, char c, Color foreground, Color background, byte alpha = Style.MaxAlpha, StyleAttributes styleAttributes = StyleAttributes.None)
    {
        Fill(surface, c, new Style(foreground, background, alpha, styleAttributes));
    }

    /// <summary>Fills the entire surface with the specified character and foreground color, using a transparent background.</summary>
    /// <param name="surface">The surface to fill.</param>
    /// <param name="c">The character to fill with.</param>
    /// <param name="foreground">The foreground color applied to every cell.</param>
    /// <param name="styleAttributes">Text style attributes applied to every cell.</param>
    public static void Fill(this ISurface surface, char c, Color foreground, StyleAttributes styleAttributes = StyleAttributes.None)
    {
        surface.Fill(c, foreground, Color.Black, Style.MinAlpha, styleAttributes: styleAttributes);
    }

    /// <summary>Fills the entire surface with a background color.</summary>
    /// <param name="surface">The surface to fill.</param>
    /// <param name="background">The background color applied to every cell.</param>
    /// <param name="alpha">The opacity (0-255) of the background color. Partial alpha blends over existing content.</param>
    public static void Fill(this ISurface surface, Color background, byte alpha = Style.MaxAlpha)
    {
        surface.Fill(Surface.BackgroundCharacter, background, background, alpha);
    }

    /// <summary>Writes another surface onto this surface at the specified offset.
    /// Characters and styles from the source surface are composited onto this surface. Alpha blending is applied per-cell.</summary>
    /// <param name="target">The surface to write to.</param>
    /// <param name="source">The target surface to write from.</param>
    /// <param name="xOffset">The X offset on the target surface where the source will be placed.</param>
    /// <param name="yOffset">The Y offset on the target surface where the source will be placed.</param>
    /// <param name="alpha">The opacity (0-255) applied to the composited source surface.</param>
    public static void Write(this ISurface target, ISurface source, int xOffset, int yOffset, byte alpha = Style.MaxAlpha)
    {
        int w = Math.Min(xOffset + source.Width, target.Width);
        int h = Math.Min(yOffset + source.Height, target.Height);

        for (int x = Math.Max(xOffset, 0); x < w; x++)
        {
            for (int y = Math.Max(yOffset, 0); y < h; y++)
            {
                char c = source.GetChar(x - xOffset, y - yOffset);
                Style style = source.GetStyle(x - xOffset, y - yOffset) with { Alpha = alpha };
                target.Write(c, x, y, style);
            }
        }
    }

    /// <summary>Writes a single character at the specified position with the given colors and style attributes.</summary>
    /// <param name="target">The surface to write to.</param>
    /// <param name="c">The character to write.</param>
    /// <param name="x">The X coordinate of the cell.</param>
    /// <param name="y">The Y coordinate of the cell.</param>
    /// <param name="foreground">The foreground color.</param>
    /// <param name="background">The background color.</param>
    /// <param name="alpha">The opacity (0-255) of the background color.</param>
    /// <param name="styleAttributes">Text style attributes to apply.</param>
    public static void Write(this ISurface target, char c, int x, int y, Color foreground, Color background, byte alpha = Style.MaxAlpha, StyleAttributes styleAttributes = StyleAttributes.None)
    {
        target.Write(c, x, y, new Style(foreground, background, alpha, styleAttributes));
    }

    /// <summary>Writes a single character at the specified position with the given foreground color, using a transparent background.</summary>
    /// <param name="target">The surface to write to.</param>
    /// <param name="c">The character to write.</param>
    /// <param name="x">The X coordinate of the cell.</param>
    /// <param name="y">The Y coordinate of the cell.</param>
    /// <param name="foreground">The foreground color.</param>
    /// <param name="styleAttributes">Text style attributes to apply.</param>
    public static void Write(this ISurface target, char c, int x, int y, Color foreground, StyleAttributes styleAttributes = StyleAttributes.None)
    {
        target.Write(c, x, y, foreground, Color.Black, Style.MinAlpha, styleAttributes: styleAttributes);
    }

    /// <summary>Writes a background color at the specified position.</summary>
    /// <param name="target">The surface to write to.</param>
    /// <param name="x">The X coordinate of the cell.</param>
    /// <param name="y">The Y coordinate of the cell.</param>
    /// <param name="background">The background color.</param>
    /// <param name="alpha">The opacity (0-255) of the background color. Partial alpha blends over existing content.</param>
    public static void Write(this ISurface target, int x, int y, Color background, byte alpha = Style.MaxAlpha)
    {
        target.Write(Surface.BackgroundCharacter, x, y, background, background, alpha);
    }

    /// <summary>Determines whether the specified position lies within the bounds of the surface.</summary>
    /// <param name="surface">The surface to test.</param>
    /// <param name="x">The X coordinate to test.</param>
    /// <param name="y">The Y coordinate to test.</param>
    /// <returns><see langword="true"/> if the position is inside the surface; otherwise <see langword="false"/>.</returns>
    public static bool Contains(this ISurface surface, int x, int y)
    {
        return (uint)x < surface.Width && (uint)y < surface.Height;
    }

    /// <summary>Draws a border around the edge of the surface, optionally with a title.</summary>
    /// <param name="surface">The surface to draw the border on.</param>
    /// <param name="title">An optional title written onto the top border using the theme's border renderer.</param>
    /// <param name="thin">When <see langword="true"/>, draws thin (single-line) borders instead of thick ones.</param>
    public static void Borders(this ISurface surface, string title = "", bool thin = false)
    {
        char borderCharacter = thin ? Scoria.Rendering.Borders.ThinBorderCharacter : Scoria.Rendering.Borders.ThickBorderCharacter;

        Style style = surface.Theme.Border.Style;
        for (int x = 0; x < surface.Width; x++)
        {
            surface.Write(borderCharacter, x, 0, style);
            surface.Write(borderCharacter, x, surface.Height - 1, style);
        }
        for (int y = 0; y < surface.Height; y++)
        {
            surface.Write(borderCharacter, 0, y, style);
            surface.Write(borderCharacter, surface.Width - 1, y, style);
        }

        if (!string.IsNullOrEmpty(title))
        {
            surface.Theme.Border.Resolver.WriteTitle(surface, title);
        }
    }

    /// <summary>Joins adjacent border cells into the appropriate corner and junction glyphs.</summary>
    /// <param name="surface">The surface whose border cells are expanded in place.</param>
    public static void ExpandBorders(this ISurface surface)
    {
        surface.Theme.Border.Resolver.ExpandBorders(surface);
    }
}
