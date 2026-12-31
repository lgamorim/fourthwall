using Fourthwall.Domain.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class SceneChoiceTests
{
    [Fact]
    public void Should_HoldTheChoice_When_ChoiceIsAddedToAChoiceScene()
    {
        var scene = TestScenes.Choice();
        var label = new ChoiceLabel("Cross the bridge");
        var targetSceneId = Guid.NewGuid();

        var choiceId = scene.AddChoice(label, targetSceneId);

        var choice = Assert.Single(scene.Choices);
        Assert.Equal(choiceId, choice.Id);
        Assert.Equal(label, choice.Label);
        Assert.Equal(targetSceneId, choice.TargetSceneId);
        Assert.Equal(0, choice.Position);
    }

    [Fact]
    public void Should_AppendTheChoice_When_AnotherChoiceIsAdded()
    {
        var scene = TestScenes.Choice();
        var firstId = scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());

        var secondId = scene.AddChoice(new ChoiceLabel("Wade the river"), Guid.NewGuid());

        Assert.NotEqual(firstId, secondId);
        Assert.Equal([firstId, secondId], scene.Choices.Select(choice => choice.Id));
        Assert.Equal([0, 1], scene.Choices.Select(choice => choice.Position));
    }

    [Fact]
    public void Should_HoldTheChoice_When_ChoiceTargetsItsOwnScene()
    {
        var scene = TestScenes.Choice();

        scene.AddChoice(new ChoiceLabel("Wait"), scene.Id);

        var choice = Assert.Single(scene.Choices);
        Assert.Equal(scene.Id, choice.TargetSceneId);
    }

    [Fact]
    public void Should_HoldBothChoices_When_TwoChoicesTargetTheSameScene()
    {
        var scene = TestScenes.Choice();
        var targetSceneId = Guid.NewGuid();

        scene.AddChoice(new ChoiceLabel("Cross the bridge"), targetSceneId);
        scene.AddChoice(new ChoiceLabel("Wade the river"), targetSceneId);

        Assert.Equal([targetSceneId, targetSceneId], scene.Choices.Select(choice => choice.TargetSceneId));
    }

    [Theory]
    [InlineData(SceneKind.Linear)]
    [InlineData(SceneKind.Ending)]
    public void Should_ThrowChoiceOnNonChoiceSceneException_When_ChoiceIsAddedToAnotherKind(SceneKind kind)
    {
        var scene = TestScenes.OfKind(kind);

        Assert.Throws<ChoiceOnNonChoiceSceneException>(
            () => scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid()));

        Assert.Empty(scene.Choices);
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_ChoiceIsAddedWithNoLabel()
    {
        var scene = TestScenes.Choice();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => scene.AddChoice(null!, Guid.NewGuid()));
    }

    [Fact]
    public void Should_HaveTheNewLabel_When_ChoiceIsRelabelled()
    {
        var scene = TestScenes.Choice();
        var targetSceneId = Guid.NewGuid();
        var choiceId = scene.AddChoice(new ChoiceLabel("Cross the bridge"), targetSceneId);
        var label = new ChoiceLabel("Run across the bridge");

        scene.RelabelChoice(choiceId, label);

        var choice = Assert.Single(scene.Choices);
        Assert.Equal(label, choice.Label);
        Assert.Equal(targetSceneId, choice.TargetSceneId);
    }

    [Fact]
    public void Should_ThrowChoiceNotFoundException_When_RelabelledChoiceIsNotInTheScene()
    {
        var scene = TestScenes.Choice();
        scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());

        Assert.Throws<ChoiceNotFoundException>(
            () => scene.RelabelChoice(Guid.NewGuid(), new ChoiceLabel("Run across the bridge")));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_ChoiceIsRelabelledWithNoLabel()
    {
        var scene = TestScenes.Choice();
        var choiceId = scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => scene.RelabelChoice(choiceId, null!));
    }

    [Fact]
    public void Should_HaveTheNewTarget_When_ChoiceIsRetargeted()
    {
        var scene = TestScenes.Choice();
        var label = new ChoiceLabel("Cross the bridge");
        var choiceId = scene.AddChoice(label, Guid.NewGuid());
        var targetSceneId = Guid.NewGuid();

        scene.RetargetChoice(choiceId, targetSceneId);

        var choice = Assert.Single(scene.Choices);
        Assert.Equal(targetSceneId, choice.TargetSceneId);
        Assert.Equal(label, choice.Label);
    }

    [Fact]
    public void Should_ThrowChoiceNotFoundException_When_RetargetedChoiceIsNotInTheScene()
    {
        var scene = TestScenes.Choice();
        scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());

        Assert.Throws<ChoiceNotFoundException>(() => scene.RetargetChoice(Guid.NewGuid(), Guid.NewGuid()));
    }

    [Fact]
    public void Should_CloseTheGap_When_ChoiceIsRemoved()
    {
        var scene = TestScenes.Choice();
        var firstId = scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());
        var secondId = scene.AddChoice(new ChoiceLabel("Wade the river"), Guid.NewGuid());
        var thirdId = scene.AddChoice(new ChoiceLabel("Turn back"), Guid.NewGuid());

        scene.RemoveChoice(secondId);

        Assert.Equal([firstId, thirdId], scene.Choices.Select(choice => choice.Id));
        Assert.Equal([0, 1], scene.Choices.Select(choice => choice.Position));
    }

    [Fact]
    public void Should_HaveNoChoices_When_TheOnlyChoiceIsRemoved()
    {
        var scene = TestScenes.Choice();
        var choiceId = scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());

        scene.RemoveChoice(choiceId);

        Assert.Empty(scene.Choices);
    }

    [Fact]
    public void Should_ThrowChoiceNotFoundException_When_RemovedChoiceIsNotInTheScene()
    {
        var scene = TestScenes.Choice();
        scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());

        Assert.Throws<ChoiceNotFoundException>(() => scene.RemoveChoice(Guid.NewGuid()));

        Assert.Single(scene.Choices);
    }

    [Theory]
    [InlineData(0, 0, new[] { 0, 1, 2 })]
    [InlineData(0, 1, new[] { 1, 0, 2 })]
    [InlineData(0, 2, new[] { 1, 2, 0 })]
    [InlineData(1, 0, new[] { 1, 0, 2 })]
    [InlineData(2, 0, new[] { 2, 0, 1 })]
    [InlineData(2, 1, new[] { 0, 2, 1 })]
    public void Should_ShiftTheOtherChoices_When_ChoiceIsMoved(int from, int to, int[] expectedOrder)
    {
        var scene = TestScenes.Choice();
        Guid[] ids =
        [
            scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid()),
            scene.AddChoice(new ChoiceLabel("Wade the river"), Guid.NewGuid()),
            scene.AddChoice(new ChoiceLabel("Turn back"), Guid.NewGuid()),
        ];

        scene.MoveChoice(ids[from], to);

        Assert.Equal(expectedOrder.Select(index => ids[index]), scene.Choices.Select(choice => choice.Id));
        Assert.Equal([0, 1, 2], scene.Choices.Select(choice => choice.Position));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    [InlineData(int.MaxValue)]
    public void Should_ThrowChoicePositionOutOfRangeException_When_ChoiceIsMovedOutsideTheList(int position)
    {
        var scene = TestScenes.Choice();
        var firstId = scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());
        var secondId = scene.AddChoice(new ChoiceLabel("Wade the river"), Guid.NewGuid());

        Assert.Throws<ChoicePositionOutOfRangeException>(() => scene.MoveChoice(firstId, position));

        Assert.Equal([firstId, secondId], scene.Choices.Select(choice => choice.Id));
    }

    [Fact]
    public void Should_ThrowChoiceNotFoundException_When_MovedChoiceIsNotInTheScene()
    {
        var scene = TestScenes.Choice();
        scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());

        Assert.Throws<ChoiceNotFoundException>(() => scene.MoveChoice(Guid.NewGuid(), 0));
    }

    [Theory]
    [InlineData(SceneKind.Linear)]
    [InlineData(SceneKind.Ending)]
    public void Should_DiscardItsChoices_When_AChoiceSceneIsChangedToAnotherKind(SceneKind kind)
    {
        var scene = TestScenes.Choice();
        scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());
        scene.AddChoice(new ChoiceLabel("Wade the river"), Guid.NewGuid());
        var outcome = kind == SceneKind.Ending ? new EndingOutcome(EndingOutcomeKind.Death, null) : null;

        scene.ChangeKind(kind, outcome);

        Assert.Empty(scene.Choices);
    }

    [Fact]
    public void Should_KeepItsChoices_When_AChoiceSceneIsChangedToChoiceAgain()
    {
        var scene = TestScenes.Choice();
        var choiceId = scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());

        scene.ChangeKind(SceneKind.Choice, null);

        var choice = Assert.Single(scene.Choices);
        Assert.Equal(choiceId, choice.Id);
    }

    [Fact]
    public void Should_KeepItsChoices_When_AKindChangeIsRefused()
    {
        var scene = TestScenes.Choice();
        scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());

        Assert.Throws<EndingWithoutOutcomeException>(() => scene.ChangeKind(SceneKind.Ending, null));

        Assert.Single(scene.Choices);
    }

    [Fact]
    public void Should_HaveNoChoices_When_ADiscardedChoiceSceneIsChangedBackToChoice()
    {
        var scene = TestScenes.Choice();
        scene.AddChoice(new ChoiceLabel("Cross the bridge"), Guid.NewGuid());
        scene.ChangeKind(SceneKind.Linear, null);

        scene.ChangeKind(SceneKind.Choice, null);

        Assert.Empty(scene.Choices);
    }
}
