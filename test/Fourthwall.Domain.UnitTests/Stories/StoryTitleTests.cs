using Fourthwall.Domain.Stories;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Stories;

public class StoryTitleTests
{
    [Fact]
    public void Should_KeepValue_When_TitleIsNotBlank()
    {
        var title = new StoryTitle("The salt road");

        Assert.Equal("The salt road", title.Value);
    }

    [Fact]
    public void Should_KeepValueAsGiven_When_TitleHasSurroundingWhitespace()
    {
        var title = new StoryTitle(" The salt road  ");

        Assert.Equal(" The salt road  ", title.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public void Should_ThrowBlankStoryTitleException_When_TitleIsBlank(string value)
    {
        Assert.Throws<BlankStoryTitleException>(() => new StoryTitle(value));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_TitleIsNull()
    {
        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => new StoryTitle(null!));
    }

    [Fact]
    public void Should_KeepValue_When_TitleHasTheMaximumLength()
    {
        var value = new string('a', StoryTitle.MaxLength);

        var title = new StoryTitle(value);

        Assert.Equal(value, title.Value);
    }

    [Fact]
    public void Should_ThrowStoryTitleTooLongException_When_TitleExceedsTheMaximumLength()
    {
        var value = new string('a', StoryTitle.MaxLength + 1);

        Assert.Throws<StoryTitleTooLongException>(() => new StoryTitle(value));
    }

    [Fact]
    public void Should_AllowTwoHundredCharacters_When_MaximumLengthIsRead()
    {
        Assert.Equal(200, StoryTitle.MaxLength);
    }

    [Fact]
    public void Should_BeEqual_When_ValuesAreEqual()
    {
        var first = new StoryTitle("The salt road");
        var second = new StoryTitle("The salt road");

        Assert.Equal(first, second);
    }
}
