using Fourthwall.Domain.Stories;
using Fourthwall.Domain.UnitTests.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Stories;

public class StartSceneSelectionTests
{
    [Fact]
    public void Should_StartAtTheScene_When_TheSceneIsOfTheStory()
    {
        var story = TestStories.New();
        var scene = TestScenes.Choice(story.Id);

        StartSceneSelection.SetStartScene(story, scene);

        Assert.Equal(scene.Id, story.StartSceneId);
    }

    [Fact]
    public void Should_StartAtTheLaterScene_When_AnotherSceneOfTheStoryIsChosen()
    {
        var story = TestStories.New();
        StartSceneSelection.SetStartScene(story, TestScenes.Choice(story.Id));
        var scene = TestScenes.Linear(story.Id);

        StartSceneSelection.SetStartScene(story, scene);

        Assert.Equal(scene.Id, story.StartSceneId);
    }

    [Fact]
    public void Should_ThrowStartSceneInAnotherStoryException_When_TheSceneIsOfAnotherStory()
    {
        var story = TestStories.New();
        var scene = TestScenes.Choice();

        Assert.Throws<StartSceneInAnotherStoryException>(() => StartSceneSelection.SetStartScene(story, scene));

        Assert.Null(story.StartSceneId);
    }

    [Fact]
    public void Should_KeepItsStartScene_When_ASceneOfAnotherStoryIsRefused()
    {
        var story = TestStories.New();
        var start = TestScenes.Choice(story.Id);
        StartSceneSelection.SetStartScene(story, start);

        Assert.Throws<StartSceneInAnotherStoryException>(
            () => StartSceneSelection.SetStartScene(story, TestScenes.Choice()));

        Assert.Equal(start.Id, story.StartSceneId);
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_AStartSceneIsChosenForNoStory()
    {
        var scene = TestScenes.Choice();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => StartSceneSelection.SetStartScene(null!, scene));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_TheStartSceneIsNoScene()
    {
        var story = TestStories.New();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => StartSceneSelection.SetStartScene(story, null!));

        Assert.Null(story.StartSceneId);
    }
}
