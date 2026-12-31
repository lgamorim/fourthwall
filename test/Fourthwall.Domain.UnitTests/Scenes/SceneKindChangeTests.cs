using Fourthwall.Domain.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class SceneKindChangeTests
{
    [Fact]
    public void Should_BeLinear_When_KindIsChangedToLinear()
    {
        var scene = TestScenes.Choice();

        scene.ChangeKind(SceneKind.Linear, null);

        Assert.Equal(SceneKind.Linear, scene.Kind);
        Assert.Null(scene.Outcome);
    }

    [Fact]
    public void Should_BeAnEndingWithTheOutcome_When_KindIsChangedToEnding()
    {
        var scene = TestScenes.Choice();
        var outcome = new EndingOutcome(EndingOutcomeKind.Victory, null);

        scene.ChangeKind(SceneKind.Ending, outcome);

        Assert.Equal(SceneKind.Ending, scene.Kind);
        Assert.Equal(outcome, scene.Outcome);
    }

    [Fact]
    public void Should_ReplaceTheOutcome_When_AnEndingIsChangedToEndingAgain()
    {
        var scene = TestScenes.Ending();
        var outcome = new EndingOutcome(EndingOutcomeKind.Other, "Lost at sea");

        scene.ChangeKind(SceneKind.Ending, outcome);

        Assert.Equal(SceneKind.Ending, scene.Kind);
        Assert.Equal(outcome, scene.Outcome);
    }

    [Theory]
    [InlineData(SceneKind.Choice)]
    [InlineData(SceneKind.Linear)]
    public void Should_DiscardTheOutcome_When_AnEndingIsChangedToAnotherKind(SceneKind kind)
    {
        var scene = TestScenes.Ending();

        scene.ChangeKind(kind, null);

        Assert.Equal(kind, scene.Kind);
        Assert.Null(scene.Outcome);
    }

    [Fact]
    public void Should_ThrowEndingWithoutOutcomeException_When_KindIsChangedToEndingWithoutAnOutcome()
    {
        var scene = TestScenes.Choice();

        Assert.Throws<EndingWithoutOutcomeException>(() => scene.ChangeKind(SceneKind.Ending, null));
    }

    [Theory]
    [InlineData(SceneKind.Choice)]
    [InlineData(SceneKind.Linear)]
    public void Should_ThrowOutcomeOnNonEndingSceneException_When_AnotherKindIsGivenAnOutcome(SceneKind kind)
    {
        var scene = TestScenes.Choice();
        var outcome = new EndingOutcome(EndingOutcomeKind.Death, null);

        Assert.Throws<OutcomeOnNonEndingSceneException>(() => scene.ChangeKind(kind, outcome));
    }

    [Fact]
    public void Should_ThrowArgumentOutOfRangeException_When_KindIsNotDefined()
    {
        var scene = TestScenes.Choice();

        Assert.Throws<ArgumentOutOfRangeException>(() => scene.ChangeKind((SceneKind)99, null));
    }

    [Fact]
    public void Should_KeepItsKindAndOutcome_When_AKindChangeIsRefused()
    {
        var scene = TestScenes.Ending();
        var outcome = scene.Outcome;

        Assert.Throws<OutcomeOnNonEndingSceneException>(() => scene.ChangeKind(SceneKind.Linear, outcome));

        Assert.Equal(SceneKind.Ending, scene.Kind);
        Assert.Equal(outcome, scene.Outcome);
    }

    [Fact]
    public void Should_KeepItsContentAndChapter_When_KindIsChanged()
    {
        var scene = TestScenes.Choice();
        var chapterId = scene.ChapterId;
        var title = new SceneTitle("The crossing");
        scene.SetTitle(title);
        scene.SetText("The river runs high.");

        scene.ChangeKind(SceneKind.Ending, new EndingOutcome(EndingOutcomeKind.Death, null));

        Assert.Equal(title, scene.Title);
        Assert.Equal("The river runs high.", scene.Text);
        Assert.Equal(chapterId, scene.ChapterId);
    }
}
