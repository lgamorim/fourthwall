using Fourthwall.Domain.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class SceneTitleAndTextTests
{
    [Fact]
    public void Should_HaveTheTitle_When_TitleIsSet()
    {
        var scene = TestScenes.Choice();
        var title = new SceneTitle("The crossing");

        scene.SetTitle(title);

        Assert.Equal(title, scene.Title);
    }

    [Fact]
    public void Should_ReplaceTheTitle_When_TitleIsSetAgain()
    {
        var scene = TestScenes.Choice();
        scene.SetTitle(new SceneTitle("The crossing"));
        var title = new SceneTitle("The far bank");

        scene.SetTitle(title);

        Assert.Equal(title, scene.Title);
    }

    [Fact]
    public void Should_HaveNoTitle_When_TitleIsSetToNull()
    {
        var scene = TestScenes.Choice();
        scene.SetTitle(new SceneTitle("The crossing"));

        scene.SetTitle(null);

        Assert.Null(scene.Title);
    }

    [Fact]
    public void Should_HaveTheText_When_TextIsSet()
    {
        var scene = TestScenes.Choice();

        scene.SetText("The river runs high.\n\nA rope bridge sways above it.");

        Assert.Equal("The river runs high.\n\nA rope bridge sways above it.", scene.Text);
    }

    [Fact]
    public void Should_HaveEmptyText_When_TextIsSetToEmpty()
    {
        var scene = TestScenes.Choice();
        scene.SetText("The river runs high.");

        scene.SetText(string.Empty);

        Assert.Equal(string.Empty, scene.Text);
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_TextIsNull()
    {
        var scene = TestScenes.Choice();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => scene.SetText(null!));
    }
}
