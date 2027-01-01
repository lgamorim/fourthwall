using Fourthwall.Domain.Scenes;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class SceneLinkingTests
{
    private static readonly ChoiceLabel Label = new("Take the ferry");

    [Fact]
    public void Should_AddAChoiceThatLeadsToTheTarget_When_TheTargetIsInTheSameStory()
    {
        var scene = TestScenes.Choice();
        var target = TestScenes.Linear(scene.StoryId);

        var choiceId = SceneLinking.AddChoice(scene, Label, target);

        var choice = Assert.Single(scene.Choices);
        Assert.Equal(choiceId, choice.Id);
        Assert.Equal(Label, choice.Label);
        Assert.Equal(target.Id, choice.TargetSceneId);
    }

    [Fact]
    public void Should_AddAChoiceThatLeadsBackToTheScene_When_TheTargetIsTheSceneItself()
    {
        var scene = TestScenes.Choice();

        SceneLinking.AddChoice(scene, Label, scene);

        Assert.Equal(scene.Id, Assert.Single(scene.Choices).TargetSceneId);
    }

    [Fact]
    public void Should_ThrowTransitionTargetInAnotherStoryException_When_AChoiceIsAddedToASceneOfAnotherStory()
    {
        var scene = TestScenes.Choice();
        var target = TestScenes.Choice();

        Assert.Throws<TransitionTargetInAnotherStoryException>(() => SceneLinking.AddChoice(scene, Label, target));

        Assert.Empty(scene.Choices);
    }

    [Theory]
    [InlineData(SceneKind.Linear)]
    [InlineData(SceneKind.Ending)]
    public void Should_ThrowChoiceOnNonChoiceSceneException_When_AChoiceIsAddedToAnotherKind(SceneKind kind)
    {
        var scene = TestScenes.OfKind(kind);
        var target = TestScenes.Choice(scene.StoryId);

        Assert.Throws<ChoiceOnNonChoiceSceneException>(() => SceneLinking.AddChoice(scene, Label, target));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_AChoiceIsAddedToNoScene()
    {
        var target = TestScenes.Choice();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => SceneLinking.AddChoice(null!, Label, target));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_AChoiceIsAddedWithNoLabel()
    {
        var scene = TestScenes.Choice();
        var target = TestScenes.Choice(scene.StoryId);

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => SceneLinking.AddChoice(scene, null!, target));

        Assert.Empty(scene.Choices);
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_AChoiceIsAddedWithNoTarget()
    {
        var scene = TestScenes.Choice();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => SceneLinking.AddChoice(scene, Label, null!));

        Assert.Empty(scene.Choices);
    }

    [Fact]
    public void Should_LeadToTheNewTarget_When_AChoiceIsRetargetedWithinTheStory()
    {
        var scene = TestScenes.Choice();
        var choiceId = SceneLinking.AddChoice(scene, Label, TestScenes.Choice(scene.StoryId));
        var target = TestScenes.Ending(scene.StoryId);

        SceneLinking.RetargetChoice(scene, choiceId, target);

        Assert.Equal(target.Id, Assert.Single(scene.Choices).TargetSceneId);
    }

    [Fact]
    public void Should_ThrowTransitionTargetInAnotherStoryException_When_AChoiceIsRetargetedToASceneOfAnotherStory()
    {
        var scene = TestScenes.Choice();
        var firstTarget = TestScenes.Choice(scene.StoryId);
        var choiceId = SceneLinking.AddChoice(scene, Label, firstTarget);
        var target = TestScenes.Choice();

        Assert.Throws<TransitionTargetInAnotherStoryException>(
            () => SceneLinking.RetargetChoice(scene, choiceId, target));

        Assert.Equal(firstTarget.Id, Assert.Single(scene.Choices).TargetSceneId);
    }

    [Fact]
    public void Should_ThrowChoiceNotFoundException_When_AChoiceTheSceneDoesNotHoldIsRetargeted()
    {
        var scene = TestScenes.Choice();
        var target = TestScenes.Choice(scene.StoryId);

        Assert.Throws<ChoiceNotFoundException>(() => SceneLinking.RetargetChoice(scene, Guid.NewGuid(), target));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_AChoiceOfNoSceneIsRetargeted()
    {
        var target = TestScenes.Choice();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => SceneLinking.RetargetChoice(null!, Guid.NewGuid(), target));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_AChoiceIsRetargetedToNoTarget()
    {
        var scene = TestScenes.Choice();
        var firstTarget = TestScenes.Choice(scene.StoryId);
        var choiceId = SceneLinking.AddChoice(scene, Label, firstTarget);

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => SceneLinking.RetargetChoice(scene, choiceId, null!));

        Assert.Equal(firstTarget.Id, Assert.Single(scene.Choices).TargetSceneId);
    }

    [Fact]
    public void Should_HaveTheTargetAsItsFollowUp_When_TheTargetIsInTheSameStory()
    {
        var scene = TestScenes.Linear();
        var target = TestScenes.Ending(scene.StoryId);

        SceneLinking.SetFollowUp(scene, target);

        Assert.Equal(target.Id, scene.FollowUpSceneId);
    }

    [Fact]
    public void Should_HaveItselfAsItsFollowUp_When_TheTargetIsTheSceneItself()
    {
        var scene = TestScenes.Linear();

        SceneLinking.SetFollowUp(scene, scene);

        Assert.Equal(scene.Id, scene.FollowUpSceneId);
    }

    [Fact]
    public void Should_ThrowTransitionTargetInAnotherStoryException_When_TheFollowUpIsASceneOfAnotherStory()
    {
        var scene = TestScenes.Linear();
        var firstTarget = TestScenes.Ending(scene.StoryId);
        SceneLinking.SetFollowUp(scene, firstTarget);
        var target = TestScenes.Ending();

        Assert.Throws<TransitionTargetInAnotherStoryException>(() => SceneLinking.SetFollowUp(scene, target));

        Assert.Equal(firstTarget.Id, scene.FollowUpSceneId);
    }

    [Theory]
    [InlineData(SceneKind.Choice)]
    [InlineData(SceneKind.Ending)]
    public void Should_ThrowFollowUpOnNonLinearSceneException_When_AFollowUpIsSetOnAnotherKind(SceneKind kind)
    {
        var scene = TestScenes.OfKind(kind);
        var target = TestScenes.Choice(scene.StoryId);

        Assert.Throws<FollowUpOnNonLinearSceneException>(() => SceneLinking.SetFollowUp(scene, target));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_AFollowUpIsSetOnNoScene()
    {
        var target = TestScenes.Choice();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => SceneLinking.SetFollowUp(null!, target));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_TheFollowUpIsNoScene()
    {
        var scene = TestScenes.Linear();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => SceneLinking.SetFollowUp(scene, null!));

        Assert.Null(scene.FollowUpSceneId);
    }
}
