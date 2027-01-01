using Fourthwall.Domain.Scenes;
using Fourthwall.Domain.Stories;
using Fourthwall.Domain.UnitTests.Stories;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class SceneDeletionTests
{
    [Fact]
    public void Should_RemoveEveryChoiceThatLeadsToTheScene_When_ASceneIsDeleted()
    {
        var story = TestStories.New();
        var deleted = NewScene(story);
        var kept = NewScene(story);
        var scene = NewScene(story);
        SceneLinking.AddChoice(scene, new ChoiceLabel("Climb the wall"), deleted);
        var keptChoiceId = SceneLinking.AddChoice(scene, new ChoiceLabel("Wait for dark"), kept);
        SceneLinking.AddChoice(scene, new ChoiceLabel("Bribe the guard"), deleted);
        var lastChoiceId = SceneLinking.AddChoice(scene, new ChoiceLabel("Turn back"), scene);

        SceneDeletion.RemoveReferences(deleted, story, [scene]);

        Assert.Equal([keptChoiceId, lastChoiceId], scene.Choices.Select(choice => choice.Id));
        Assert.Equal([0, 1], scene.Choices.Select(choice => choice.Position));
    }

    [Fact]
    public void Should_ClearTheFollowUp_When_ALinearSceneLeadsToTheDeletedScene()
    {
        var story = TestStories.New();
        var deleted = NewScene(story);
        var scene = NewLinearScene(story);
        SceneLinking.SetFollowUp(scene, deleted);

        SceneDeletion.RemoveReferences(deleted, story, [scene]);

        Assert.Null(scene.FollowUpSceneId);
        Assert.Equal(SceneKind.Linear, scene.Kind);
    }

    [Fact]
    public void Should_KeepItsFollowUp_When_ALinearSceneLeadsToAnotherScene()
    {
        var story = TestStories.New();
        var deleted = NewScene(story);
        var kept = NewScene(story);
        var scene = NewLinearScene(story);
        SceneLinking.SetFollowUp(scene, kept);

        SceneDeletion.RemoveReferences(deleted, story, [scene]);

        Assert.Equal(kept.Id, scene.FollowUpSceneId);
    }

    [Fact]
    public void Should_RemoveTheTransitionsOfEveryScene_When_SeveralScenesLeadToTheDeletedScene()
    {
        var story = TestStories.New();
        var deleted = NewScene(story);
        var choiceScene = NewScene(story);
        SceneLinking.AddChoice(choiceScene, new ChoiceLabel("Climb the wall"), deleted);
        var linearScene = NewLinearScene(story);
        SceneLinking.SetFollowUp(linearScene, deleted);
        var ending = TestScenes.Ending(story.Id);

        SceneDeletion.RemoveReferences(deleted, story, [choiceScene, linearScene, ending]);

        Assert.Empty(choiceScene.Choices);
        Assert.Null(linearScene.FollowUpSceneId);
        Assert.Equal(SceneKind.Ending, ending.Kind);
    }

    [Fact]
    public void Should_ClearTheStartScene_When_TheDeletedSceneWasTheStart()
    {
        var story = TestStories.New();
        var deleted = NewScene(story);
        StartSceneSelection.SetStartScene(story, deleted);

        SceneDeletion.RemoveReferences(deleted, story, []);

        Assert.Null(story.StartSceneId);
    }

    [Fact]
    public void Should_KeepTheStartScene_When_AnotherSceneIsDeleted()
    {
        var story = TestStories.New();
        var start = NewScene(story);
        StartSceneSelection.SetStartScene(story, start);
        var deleted = NewScene(story);

        SceneDeletion.RemoveReferences(deleted, story, [start]);

        Assert.Equal(start.Id, story.StartSceneId);
    }

    [Fact]
    public void Should_HaveNoStartScene_When_ASceneIsDeletedFromAStoryWithoutOne()
    {
        var story = TestStories.New();
        var deleted = NewScene(story);

        SceneDeletion.RemoveReferences(deleted, story, []);

        Assert.Null(story.StartSceneId);
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_NoSceneIsDeleted()
    {
        var story = TestStories.New();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => SceneDeletion.RemoveReferences(null!, story, []));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_ASceneOfNoStoryIsDeleted()
    {
        var deleted = TestScenes.Choice();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => SceneDeletion.RemoveReferences(deleted, null!, []));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_ASceneIsDeletedWithNoScenesGiven()
    {
        var story = TestStories.New();
        var deleted = NewScene(story);
        StartSceneSelection.SetStartScene(story, deleted);

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => SceneDeletion.RemoveReferences(deleted, story, null!));

        Assert.Equal(deleted.Id, story.StartSceneId);
    }

    private static Scene NewScene(Story story) =>
        SceneChapterAssignment.CreateScene(Guid.NewGuid(), story, story.Chapters.First().Id);

    private static Scene NewLinearScene(Story story)
    {
        var scene = NewScene(story);
        scene.ChangeKind(SceneKind.Linear, null);
        return scene;
    }
}
