using Fourthwall.Domain.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class ChoiceLabelTests
{
    [Fact]
    public void Should_KeepValue_When_LabelIsNotBlank()
    {
        var label = new ChoiceLabel("Open the door");

        Assert.Equal("Open the door", label.Value);
    }

    [Fact]
    public void Should_KeepValueAsGiven_When_LabelHasSurroundingWhitespace()
    {
        var label = new ChoiceLabel("  Open the door ");

        Assert.Equal("  Open the door ", label.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("\t\r\n")]
    public void Should_ThrowBlankChoiceLabelException_When_LabelIsBlank(string value)
    {
        Assert.Throws<BlankChoiceLabelException>(() => new ChoiceLabel(value));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_LabelIsNull()
    {
        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => new ChoiceLabel(null!));
    }

    [Fact]
    public void Should_BeEqual_When_ValuesAreEqual()
    {
        var first = new ChoiceLabel("Open the door");
        var second = new ChoiceLabel("Open the door");

        Assert.Equal(first, second);
    }
}
