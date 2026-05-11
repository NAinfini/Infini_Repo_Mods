using REPOSuite.Core.Configuration;

namespace REPOSuite.Core.Tests.Configuration;

public sealed class MenuWindowLayoutPolicyTests
{
    [Fact]
    public void ClampConstrainsWindowSizeToScreenWithMargin()
    {
        var layout = MenuWindowLayoutPolicy.Clamp(
            x: 120f,
            y: 80f,
            width: 1200f,
            height: 900f,
            screenWidth: 800f,
            screenHeight: 600f);

        Assert.Equal(760f, layout.Width);
        Assert.Equal(560f, layout.Height);
    }

    [Fact]
    public void ClampKeepsWindowPositionInsideScreenMargin()
    {
        var layout = MenuWindowLayoutPolicy.Clamp(
            x: 900f,
            y: -40f,
            width: 500f,
            height: 400f,
            screenWidth: 800f,
            screenHeight: 600f);

        Assert.Equal(280f, layout.X);
        Assert.Equal(20f, layout.Y);
    }

    [Fact]
    public void ClampUsesMinimumWindowSize()
    {
        var layout = MenuWindowLayoutPolicy.Clamp(
            x: 0f,
            y: 0f,
            width: 120f,
            height: 90f,
            screenWidth: 800f,
            screenHeight: 600f);

        Assert.Equal(420f, layout.Width);
        Assert.Equal(320f, layout.Height);
    }
}
