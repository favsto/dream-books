namespace DreamBooks.Core.Layout;

/// <summary>A window or screen area in device-independent pixels (no WPF types in Core).</summary>
public readonly record struct WindowRect(double Left, double Top, double Width, double Height)
{
    /// <summary>True when every number is finite and the size is positive.</summary>
    public bool IsValid =>
        double.IsFinite(Left) && double.IsFinite(Top) && double.IsFinite(Width) && double.IsFinite(Height)
        && Width > 0 && Height > 0;
}
