using Scoria.Events;

namespace Scoria.Drivers.Providers;

internal sealed class MouseInputProvider : IInputProvider
{
    private static int _mouseX = int.MaxValue;
    private static int _mouseY = int.MaxValue;
    private static Button _lastButton;

    public bool Enable => true;

    public void Init(IConsoleDriver driver)
    {
        driver.Enable(PrivateMode.SgrMouse, true);
        driver.Enable(PrivateMode.AnyEventMouse, true);
    }

    public void Restore(IConsoleDriver driver)
    {
        driver.Enable(PrivateMode.SgrMouse, false);
        driver.Enable(PrivateMode.AnyEventMouse, false);
    }

    public AnyEventArgs? HandleInput(ref ReadOnlySpan<char> input)
    {
        if (!TryParseSgrMouse(ref input, out int cb, out int cx, out int cy))
        {
            return null;
        }

        _mouseX = _mouseX == int.MaxValue ? cx : _mouseX;
        _mouseY = _mouseY == int.MaxValue ? cy : _mouseY;

        if ((cb & 32) == 32)
        {
            AnyEventArgs args = new MouseMoveEventArgs(cx, cy, _mouseX, _mouseY);
            _mouseX = cx;
            _mouseY = cy;
            return args;
        }
        if (cb is 64 or 65)
        {
            return new MouseScrollEventArgs(cx, cy, cb == 65);
        }

        Button button = (Button)(cb & 3);
        if (button is Button.Left or Button.Middle or Button.Right)
        {
            _lastButton = button;
            return new MouseButtonEventArgs(button, cx, cy, true);
        }

        return new MouseButtonEventArgs(_lastButton, cx, cy, false);
    }

    private static bool TryParseSgrMouse(ref ReadOnlySpan<char> input, out int cb, out int cx, out int cy)
    {
        cb = cx = cy = 0;

        int pos = 0;
        if (!input.TryReadString(ref pos, "\x1b[<"))
        {
            return false;
        }

        if (!input.TryReadNumber(ref pos, out cb) || !input.TryReadString(ref pos, ";"))
        {
            return false;
        }
        if (!input.TryReadNumber(ref pos, out cx) || !input.TryReadString(ref pos, ";"))
        {
            return false;
        }
        if (!input.TryReadNumber(ref pos, out cy) || pos >= input.Length || (input[pos] != 'm' && input[pos] != 'M'))
        {
            return false;
        }

        pos++;
        input = input[pos..];
        return true;
    }
}
