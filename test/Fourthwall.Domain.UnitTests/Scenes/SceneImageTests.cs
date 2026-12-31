using Fourthwall.Domain.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class SceneImageTests
{
    private const string Hash = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";

    [Theory]
    [InlineData(SceneKind.Choice)]
    [InlineData(SceneKind.Linear)]
    [InlineData(SceneKind.Ending)]
    public void Should_HaveTheImage_When_ImageIsAttached(SceneKind kind)
    {
        var scene = TestScenes.OfKind(kind);
        var image = new ImageReference(Hash + ".png");

        scene.AttachImage(image);

        Assert.Equal(image, scene.Image);
    }

    [Fact]
    public void Should_ReplaceTheImage_When_AnotherImageIsAttached()
    {
        var scene = TestScenes.Choice();
        scene.AttachImage(new ImageReference(Hash + ".png"));
        var image = new ImageReference(Hash + ".webp");

        scene.AttachImage(image);

        Assert.Equal(image, scene.Image);
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_NoImageIsAttached()
    {
        var scene = TestScenes.Choice();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => scene.AttachImage(null!));
    }

    [Fact]
    public void Should_HaveNoImage_When_ImageIsCleared()
    {
        var scene = TestScenes.Choice();
        scene.AttachImage(new ImageReference(Hash + ".png"));

        scene.ClearImage();

        Assert.Null(scene.Image);
    }

    [Fact]
    public void Should_HaveNoImage_When_ImageIsClearedAndThereIsNone()
    {
        var scene = TestScenes.Choice();

        scene.ClearImage();

        Assert.Null(scene.Image);
    }

    [Fact]
    public void Should_KeepItsImage_When_KindIsChanged()
    {
        var scene = TestScenes.Choice();
        var image = new ImageReference(Hash + ".png");
        scene.AttachImage(image);

        scene.ChangeKind(SceneKind.Linear, null);

        Assert.Equal(image, scene.Image);
    }
}
