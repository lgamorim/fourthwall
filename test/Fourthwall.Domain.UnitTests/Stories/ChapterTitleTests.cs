using Fourthwall.Domain.Stories;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Stories;

public class ChapterTitleTests
{
    [Fact]
    public void Should_KeepValue_When_TitleIsNotBlank()
    {
        var title = new ChapterTitle("The crossing");

        Assert.Equal("The crossing", title.Value);
    }

    [Fact]
    public void Should_KeepValueAsGiven_When_TitleHasSurroundingWhitespace()
    {
        var title = new ChapterTitle(" The crossing  ");

        Assert.Equal(" The crossing  ", title.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public void Should_ThrowBlankChapterTitleException_When_TitleIsBlank(string value)
    {
        Assert.Throws<BlankChapterTitleException>(() => new ChapterTitle(value));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_TitleIsNull()
    {
        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => new ChapterTitle(null!));
    }

    [Fact]
    public void Should_KeepValue_When_TitleHasTheMaximumLength()
    {
        var value = new string('a', ChapterTitle.MaxLength);

        var title = new ChapterTitle(value);

        Assert.Equal(value, title.Value);
    }

    [Fact]
    public void Should_ThrowChapterTitleTooLongException_When_TitleExceedsTheMaximumLength()
    {
        var value = new string('a', ChapterTitle.MaxLength + 1);

        Assert.Throws<ChapterTitleTooLongException>(() => new ChapterTitle(value));
    }

    [Fact]
    public void Should_AllowTwoHundredCharacters_When_MaximumLengthIsRead()
    {
        Assert.Equal(200, ChapterTitle.MaxLength);
    }

    [Fact]
    public void Should_BeEqual_When_ValuesAreEqual()
    {
        var first = new ChapterTitle("The crossing");
        var second = new ChapterTitle("The crossing");

        Assert.Equal(first, second);
    }
}
