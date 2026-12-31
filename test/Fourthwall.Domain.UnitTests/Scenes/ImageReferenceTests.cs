using Fourthwall.Domain.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class ImageReferenceTests
{
    private const string Hash = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";

    [Theory]
    [InlineData(Hash + ".png")]
    [InlineData(Hash + ".jpeg")]
    [InlineData(Hash + ".mp4")]
    [InlineData(Hash + ".a")]
    public void Should_KeepValue_When_ReferenceIsAHashNamedFile(string value)
    {
        var reference = new ImageReference(value);

        Assert.Equal(value, reference.Value);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("cover.png")]
    [InlineData(Hash)]
    [InlineData(Hash + ".")]
    [InlineData(Hash + "png")]
    [InlineData("0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcde.png")]
    [InlineData("0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef0.png")]
    [InlineData("0123456789ABCDEF0123456789abcdef0123456789abcdef0123456789abcdef.png")]
    [InlineData("0123456789abcdeg0123456789abcdef0123456789abcdef0123456789abcdef.png")]
    [InlineData(Hash + ".PNG")]
    [InlineData(Hash + ".p g")]
    [InlineData(Hash + ".tar.gz")]
    [InlineData(Hash + ".png\n")]
    [InlineData(" " + Hash + ".png")]
    [InlineData("../" + Hash + ".png")]
    [InlineData(Hash + ".png/..")]
    [InlineData(Hash + ".p\\g")]
    public void Should_ThrowMalformedImageReferenceException_When_ReferenceIsNotAHashNamedFile(string value)
    {
        Assert.Throws<MalformedImageReferenceException>(() => new ImageReference(value));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_ReferenceIsNull()
    {
        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => new ImageReference(null!));
    }

    [Fact]
    public void Should_BeEqual_When_ValuesAreEqual()
    {
        var first = new ImageReference(Hash + ".png");
        var second = new ImageReference(Hash + ".png");

        Assert.Equal(first, second);
    }
}
