using Fourthwall.Domain.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class SceneFollowUpTests
{
    [Fact]
    public void Should_HaveTheFollowUp_When_FollowUpIsSetOnALinearScene()
    {
        var scene = TestScenes.Linear();
        var targetSceneId = Guid.NewGuid();

        scene.SetFollowUp(targetSceneId);

        Assert.Equal(targetSceneId, scene.FollowUpSceneId);
    }

    [Fact]
    public void Should_ReplaceTheFollowUp_When_FollowUpIsSetAgain()
    {
        var scene = TestScenes.Linear();
        scene.SetFollowUp(Guid.NewGuid());
        var targetSceneId = Guid.NewGuid();

        scene.SetFollowUp(targetSceneId);

        Assert.Equal(targetSceneId, scene.FollowUpSceneId);
    }

    [Fact]
    public void Should_HaveTheFollowUp_When_FollowUpIsItsOwnScene()
    {
        var scene = TestScenes.Linear();

        scene.SetFollowUp(scene.Id);

        Assert.Equal(scene.Id, scene.FollowUpSceneId);
    }

    [Theory]
    [InlineData(SceneKind.Choice)]
    [InlineData(SceneKind.Ending)]
    public void Should_ThrowFollowUpOnNonLinearSceneException_When_FollowUpIsSetOnAnotherKind(SceneKind kind)
    {
        var scene = TestScenes.OfKind(kind);

        Assert.Throws<FollowUpOnNonLinearSceneException>(() => scene.SetFollowUp(Guid.NewGuid()));

        Assert.Null(scene.FollowUpSceneId);
    }

    [Fact]
    public void Should_HaveNoFollowUp_When_FollowUpIsCleared()
    {
        var scene = TestScenes.Linear();
        scene.SetFollowUp(Guid.NewGuid());

        scene.ClearFollowUp();

        Assert.Null(scene.FollowUpSceneId);
    }

    [Theory]
    [InlineData(SceneKind.Choice)]
    [InlineData(SceneKind.Linear)]
    [InlineData(SceneKind.Ending)]
    public void Should_HaveNoFollowUp_When_FollowUpIsClearedAndThereIsNone(SceneKind kind)
    {
        var scene = TestScenes.OfKind(kind);

        scene.ClearFollowUp();

        Assert.Null(scene.FollowUpSceneId);
    }

    [Theory]
    [InlineData(SceneKind.Choice)]
    [InlineData(SceneKind.Ending)]
    public void Should_DiscardItsFollowUp_When_ALinearSceneIsChangedToAnotherKind(SceneKind kind)
    {
        var scene = TestScenes.Linear();
        scene.SetFollowUp(Guid.NewGuid());
        var outcome = kind == SceneKind.Ending ? new EndingOutcome(EndingOutcomeKind.Victory, null) : null;

        scene.ChangeKind(kind, outcome);

        Assert.Null(scene.FollowUpSceneId);
    }

    [Fact]
    public void Should_KeepItsFollowUp_When_ALinearSceneIsChangedToLinearAgain()
    {
        var scene = TestScenes.Linear();
        var targetSceneId = Guid.NewGuid();
        scene.SetFollowUp(targetSceneId);

        scene.ChangeKind(SceneKind.Linear, null);

        Assert.Equal(targetSceneId, scene.FollowUpSceneId);
    }

    [Fact]
    public void Should_KeepItsFollowUp_When_AKindChangeIsRefused()
    {
        var scene = TestScenes.Linear();
        var targetSceneId = Guid.NewGuid();
        scene.SetFollowUp(targetSceneId);

        Assert.Throws<EndingWithoutOutcomeException>(() => scene.ChangeKind(SceneKind.Ending, null));

        Assert.Equal(targetSceneId, scene.FollowUpSceneId);
    }

    [Fact]
    public void Should_HaveNoFollowUp_When_ADiscardedLinearSceneIsChangedBackToLinear()
    {
        var scene = TestScenes.Linear();
        scene.SetFollowUp(Guid.NewGuid());
        scene.ChangeKind(SceneKind.Choice, null);

        scene.ChangeKind(SceneKind.Linear, null);

        Assert.Null(scene.FollowUpSceneId);
    }
}
