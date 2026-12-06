namespace DreamBooks.Core.Layout;

/// <summary>Keeps the main window entirely inside the visible work area of its screen (UI-01: nothing may be unreachable).</summary>
public static class WindowFit
{
    /// <summary>
    /// The <paramref name="window"/> shrunk to the <paramref name="workArea"/> if larger, then moved so that no edge is
    /// outside it. A window or work area that is not valid (not finite, empty) is returned unchanged.
    /// </summary>
    public static WindowRect Fit(WindowRect window, WindowRect workArea)
    {
        if (!window.IsValid || !workArea.IsValid)
        {
            return window;
        }

        var width = Math.Min(window.Width, workArea.Width);
        var height = Math.Min(window.Height, workArea.Height);
        var left = Math.Clamp(window.Left, workArea.Left, workArea.Left + workArea.Width - width);
        var top = Math.Clamp(window.Top, workArea.Top, workArea.Top + workArea.Height - height);
        return new WindowRect(left, top, width, height);
    }
}
