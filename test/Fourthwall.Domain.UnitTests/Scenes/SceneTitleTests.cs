using Fourthwall.Domain.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class SceneTitleTests
{
    [Fact]
    public void Should_KeepValue_When_TitleIsNotBlank()
    {
        var title = new SceneTitle("The crossing");

        Assert.Equal("The crossing", title.Value);
    }

    [Fact]
    public void Should_KeepValueAsGiven_When_TitleHasSurroundingWhitespace()
    {
        var title = new SceneTitle(" The crossing  ");

        Assert.Equal(" The crossing  ", title.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public void Should_ThrowBlankSceneTitleException_When_TitleIsBlank(string value)
    {
        Assert.Throws<BlankSceneTitleException>(() => new SceneTitle(value));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_TitleIsNull()
    {
        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => new SceneTitle(null!));
    }

    [Fact]
    public void Should_KeepValue_When_TitleHasTheMaximumLength()
    {
        var value = new string('a', SceneTitle.MaxLength);

        var title = new SceneTitle(value);

        Assert.Equal(value, title.Value);
    }

    [Fact]
    public void Should_ThrowSceneTitleTooLongException_When_TitleExceedsTheMaximumLength()
    {
        var value = new string('a', SceneTitle.MaxLength + 1);

        Assert.Throws<SceneTitleTooLongException>(() => new SceneTitle(value));
    }

    [Fact]
    public void Should_AllowTwoHundredCharacters_When_MaximumLengthIsRead()
    {
        Assert.Equal(200, SceneTitle.MaxLength);
    }

    [Fact]
    public void Should_BeEqual_When_ValuesAreEqual()
    {
        var first = new SceneTitle("The crossing");
        var second = new SceneTitle("The crossing");

        Assert.Equal(first, second);
    }
}
