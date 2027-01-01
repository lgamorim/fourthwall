using Fourthwall.Domain.Scenes;
using Fourthwall.Domain.Stories;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Stories;

public class ChapterRemovalTests
{
    [Fact]
    public void Should_RemoveTheChapter_When_NoSceneIsGiven()
    {
        var story = TestStories.New();
        var firstId = story.Chapters.Single().Id;
        var chapterId = story.AddChapter();

        ChapterRemoval.RemoveChapter(story, chapterId, []);

        Assert.Equal(firstId, Assert.Single(story.Chapters).Id);
    }

    [Fact]
    public void Should_RemoveTheChapter_When_TheScenesGivenBelongToOtherChapters()
    {
        var story = TestStories.New();
        var firstId = story.Chapters.Single().Id;
        var chapterId = story.AddChapter();
        var lastId = story.AddChapter();
        Scene[] scenes =
        [
            SceneChapterAssignment.CreateScene(Guid.NewGuid(), story, firstId),
            SceneChapterAssignment.CreateScene(Guid.NewGuid(), story, lastId),
        ];

        ChapterRemoval.RemoveChapter(story, chapterId, scenes);

        Assert.Equal([firstId, lastId], story.Chapters.Select(chapter => chapter.Id));
        Assert.Equal([0, 1], story.Chapters.Select(chapter => chapter.Position));
    }

    [Fact]
    public void Should_ThrowChapterNotEmptyException_When_AGivenSceneBelongsToTheChapter()
    {
        var story = TestStories.New();
        var firstId = story.Chapters.Single().Id;
        var chapterId = story.AddChapter();
        Scene[] scenes =
        [
            SceneChapterAssignment.CreateScene(Guid.NewGuid(), story, firstId),
            SceneChapterAssignment.CreateScene(Guid.NewGuid(), story, chapterId),
        ];

        Assert.Throws<ChapterNotEmptyException>(() => ChapterRemoval.RemoveChapter(story, chapterId, scenes));

        Assert.Equal([firstId, chapterId], story.Chapters.Select(chapter => chapter.Id));
    }

    [Fact]
    public void Should_RemoveTheChapter_When_ItsOnlySceneWasMovedToAnotherChapter()
    {
        var story = TestStories.New();
        var firstId = story.Chapters.Single().Id;
        var chapterId = story.AddChapter();
        var scene = SceneChapterAssignment.CreateScene(Guid.NewGuid(), story, chapterId);
        SceneChapterAssignment.MoveToChapter(scene, story, firstId);

        ChapterRemoval.RemoveChapter(story, chapterId, [scene]);

        Assert.Equal(firstId, Assert.Single(story.Chapters).Id);
    }

    [Fact]
    public void Should_ThrowStoryWithoutChapterException_When_TheOnlyChapterIsRemoved()
    {
        var story = TestStories.New();
        var chapterId = story.Chapters.Single().Id;

        Assert.Throws<StoryWithoutChapterException>(() => ChapterRemoval.RemoveChapter(story, chapterId, []));

        Assert.Equal(chapterId, Assert.Single(story.Chapters).Id);
    }

    [Fact]
    public void Should_ThrowChapterNotFoundException_When_AChapterTheStoryDoesNotHoldIsRemoved()
    {
        var story = TestStories.New();
        story.AddChapter();

        Assert.Throws<ChapterNotFoundException>(() => ChapterRemoval.RemoveChapter(story, Guid.NewGuid(), []));

        Assert.Equal(2, story.Chapters.Count);
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_AChapterOfNoStoryIsRemoved()
    {
        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => ChapterRemoval.RemoveChapter(null!, Guid.NewGuid(), []));
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_AChapterIsRemovedWithNoScenesGiven()
    {
        var story = TestStories.New();
        var chapterId = story.AddChapter();

        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => ChapterRemoval.RemoveChapter(story, chapterId, null!));

        Assert.Equal(2, story.Chapters.Count);
    }
}
