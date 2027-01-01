using Fourthwall.Domain.Scenes;
using Fourthwall.Domain.UnitTests.Stories;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Scenes;

public class SceneChapterAssignmentTests
{
    [Fact]
    public void Should_CreateAChoiceSceneInTheChapter_When_TheChapterIsOfTheStory()
    {
        var story = TestStories.New();
        var chapterId = story.AddChapter();
        var id = Guid.NewGuid();

        var scene = SceneChapterAssignment.CreateScene(id, story, chapterId);

        Assert.Equal(id, scene.Id);
        Assert.Equal(story.Id, scene.StoryId);
        Assert.Equal(chapterId, scene.ChapterId);
        Assert.Equal(SceneKind.Choice, scene.Kind);
        Assert.Empty(scene.Choices);
    }

    [Fact]
    public void Should_ThrowSceneChapterNotInStoryException_When_ASceneIsCreatedInAChapterOfAnotherStory()
    {
        var story = TestStories.New();
        var chapterOfAnotherStory = TestStories.New().Chapters.Single().Id;

        Assert.Throws<SceneChapterNotInStoryException>(
            () => SceneChapterAssignment.CreateScene(Guid.NewGuid(), story, chapterOfAnotherStory));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_ASceneIsCreatedInNoStory()
    {
        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(
            () => SceneChapterAssignment.CreateScene(Guid.NewGuid(), null!, Guid.NewGuid()));
    }

    [Fact]
    public void Should_BelongToTheChapter_When_ASceneIsMovedToAnotherChapterOfItsStory()
    {
        var story = TestStories.New();
        var scene = SceneChapterAssignment.CreateScene(Guid.NewGuid(), story, story.Chapters.Single().Id);
        var chapterId = story.AddChapter();

        SceneChapterAssignment.MoveToChapter(scene, story, chapterId);

        Assert.Equal(chapterId, scene.ChapterId);
        Assert.Equal(story.Id, scene.StoryId);
    }

    [Fact]
    public void Should_StayInItsChapter_When_ASceneIsMovedToTheChapterItIsIn()
    {
        var story = TestStories.New();
        var chapterId = story.Chapters.Single().Id;
        var scene = SceneChapterAssignment.CreateScene(Guid.NewGuid(), story, chapterId);

        SceneChapterAssignment.MoveToChapter(scene, story, chapterId);

        Assert.Equal(chapterId, scene.ChapterId);
    }

    [Fact]
    public void Should_ThrowSceneChapterNotInStoryException_When_ASceneIsMovedToAChapterOfAnotherStory()
    {
        var story = TestStories.New();
        var chapterId = story.Chapters.Single().Id;
        var scene = SceneChapterAssignment.CreateScene(Guid.NewGuid(), story, chapterId);
        var chapterOfAnotherStory = TestStories.New().Chapters.Single().Id;

        Assert.Throws<SceneChapterNotInStoryException>(
            () => SceneChapterAssignment.MoveToChapter(scene, story, chapterOfAnotherStory));

        Assert.Equal(chapterId, scene.ChapterId);
    }

    [Fact]
    public void Should_ThrowSceneChapterNotInStoryException_When_TheStoryGivenIsNotTheStoryOfTheScene()
    {
        var story = TestStories.New();
        var chapterId = story.Chapters.Single().Id;
        var scene = SceneChapterAssignment.CreateScene(Guid.NewGuid(), story, chapterId);
        var anotherStory = TestStories.New();

        Assert.Throws<SceneChapterNotInStoryException>(
            () => SceneChapterAssignment.MoveToChapter(scene, anotherStory, anotherStory.Chapters.Single().Id));

        Assert.Equal(chapterId, scene.ChapterId);
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_NoSceneIsMovedToAChapter()
    {
        var story = TestStories.New();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(
            () => SceneChapterAssignment.MoveToChapter(null!, story, story.Chapters.Single().Id));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_ASceneIsMovedToAChapterOfNoStory()
    {
        var scene = TestScenes.Choice();
        var chapterId = scene.ChapterId;

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(
            () => SceneChapterAssignment.MoveToChapter(scene, null!, Guid.NewGuid()));

        Assert.Equal(chapterId, scene.ChapterId);
    }
}
