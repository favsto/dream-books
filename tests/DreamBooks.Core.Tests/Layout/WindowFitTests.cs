using DreamBooks.Core.Layout;

namespace DreamBooks.Core.Tests.Layout;

public class WindowFitTests
{
    private static readonly WindowRect WorkArea = new(0, 0, 1368, 912);

    [Fact]
    public void A_window_inside_the_work_area_is_unchanged()
    {
        var window = new WindowRect(100, 50, 1200, 720);
        Assert.Equal(window, WindowFit.Fit(window, WorkArea));
    }

    [Fact]
    public void A_window_taller_than_the_work_area_is_shrunk_to_it()
    {
        var fitted = WindowFit.Fit(new WindowRect(0, 0, 1200, 1000), WorkArea);
        Assert.Equal(new WindowRect(0, 0, 1200, 912), fitted);
    }

    [Fact]
    public void A_window_wider_than_the_work_area_is_shrunk_to_it()
    {
        var fitted = WindowFit.Fit(new WindowRect(0, 0, 1500, 700), WorkArea);
        Assert.Equal(new WindowRect(0, 0, 1368, 700), fitted);
    }

    [Fact]
    public void A_window_sticking_out_to_the_right_and_bottom_is_moved_back()
    {
        var fitted = WindowFit.Fit(new WindowRect(500, 400, 1200, 720), WorkArea);
        Assert.Equal(new WindowRect(168, 192, 1200, 720), fitted);
    }

    [Fact]
    public void A_window_sticking_out_to_the_left_and_top_is_moved_back()
    {
        var fitted = WindowFit.Fit(new WindowRect(-300, -80, 1200, 720), WorkArea);
        Assert.Equal(new WindowRect(0, 0, 1200, 720), fitted);
    }

    [Fact]
    public void A_work_area_not_at_the_origin_is_respected()
    {
        var secondScreen = new WindowRect(1920, 40, 1000, 600);
        var fitted = WindowFit.Fit(new WindowRect(0, 0, 1200, 720), secondScreen);
        Assert.Equal(new WindowRect(1920, 40, 1000, 600), fitted);
    }

    [Fact]
    public void A_broken_window_or_work_area_gives_the_window_back_unchanged()
    {
        var broken = new WindowRect(double.NaN, 0, 1200, 720);
        Assert.Equal(broken.Width, WindowFit.Fit(broken, WorkArea).Width);
        var window = new WindowRect(10, 10, 1200, 720);
        Assert.Equal(window, WindowFit.Fit(window, new WindowRect(0, 0, 0, 0)));
    }
}
