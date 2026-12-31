using Fourthwall.Domain.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class SceneCreationTests
{
    [Fact]
    public void Should_KeepTheIdsItIsGiven_When_SceneIsCreated()
    {
        var id = Guid.NewGuid();
        var storyId = Guid.NewGuid();
        var chapterId = Guid.NewGuid();

        var scene = new Scene(id, storyId, chapterId);

        Assert.Equal(id, scene.Id);
        Assert.Equal(storyId, scene.StoryId);
        Assert.Equal(chapterId, scene.ChapterId);
    }

    [Fact]
    public void Should_BeAChoiceSceneWithNoChoices_When_SceneIsCreated()
    {
        var scene = new Scene(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        Assert.Equal(SceneKind.Choice, scene.Kind);
        Assert.Empty(scene.Choices);
    }

    [Fact]
    public void Should_HaveNoContent_When_SceneIsCreated()
    {
        var scene = new Scene(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        Assert.Null(scene.Title);
        Assert.Equal(string.Empty, scene.Text);
        Assert.Null(scene.Image);
    }

    [Fact]
    public void Should_HaveNoOutcomeAndNoFollowUp_When_SceneIsCreated()
    {
        var scene = new Scene(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

        Assert.Null(scene.Outcome);
        Assert.Null(scene.FollowUpSceneId);
    }
}
