using Fourthwall.Domain.Stories;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Stories;

public class StoryTitleAndStartSceneTests
{
    [Fact]
    public void Should_HoldTheNewTitle_When_StoryIsRenamed()
    {
        var story = TestStories.New();
        var title = new StoryTitle("The road of salt");

        story.Rename(title);

        Assert.Equal(title, story.Title);
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_StoryIsRenamedToNull()
    {
        var story = TestStories.New();
        var title = story.Title;

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => story.Rename(null!));

        Assert.Equal(title, story.Title);
    }

    [Fact]
    public void Should_HoldTheStartScene_When_StartSceneIsSet()
    {
        var story = TestStories.New();
        var sceneId = Guid.NewGuid();

        story.SetStartScene(sceneId);

        Assert.Equal(sceneId, story.StartSceneId);
    }

    [Fact]
    public void Should_HoldTheLaterStartScene_When_StartSceneIsSetAgain()
    {
        var story = TestStories.New();
        story.SetStartScene(Guid.NewGuid());
        var sceneId = Guid.NewGuid();

        story.SetStartScene(sceneId);

        Assert.Equal(sceneId, story.StartSceneId);
    }

    [Fact]
    public void Should_HaveNoStartScene_When_StartSceneIsCleared()
    {
        var story = TestStories.New();
        story.SetStartScene(Guid.NewGuid());

        story.ClearStartScene();

        Assert.Null(story.StartSceneId);
    }

    [Fact]
    public void Should_HaveNoStartScene_When_StartSceneIsClearedWithoutOne()
    {
        var story = TestStories.New();

        story.ClearStartScene();

        Assert.Null(story.StartSceneId);
    }
}
