using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class SceneChapterTests
{
    [Fact]
    public void Should_BelongToTheNewChapter_When_SceneIsMovedToAnotherChapter()
    {
        var scene = TestScenes.Choice();
        var chapterId = Guid.NewGuid();

        scene.MoveToChapter(chapterId);

        Assert.Equal(chapterId, scene.ChapterId);
    }

    [Fact]
    public void Should_StayInItsStory_When_SceneIsMovedToAnotherChapter()
    {
        var scene = TestScenes.Choice();
        var storyId = scene.StoryId;

        scene.MoveToChapter(Guid.NewGuid());

        Assert.Equal(storyId, scene.StoryId);
    }
}
