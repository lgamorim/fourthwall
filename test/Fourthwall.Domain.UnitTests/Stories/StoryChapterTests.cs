using Fourthwall.Domain.Stories;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Stories;

public class StoryChapterTests
{
    [Fact]
    public void Should_AppendAnUntitledChapter_When_ChapterIsAdded()
    {
        var story = TestStories.New();
        var firstId = story.Chapters.Single().Id;

        var addedId = story.AddChapter();

        Assert.NotEqual(firstId, addedId);
        Assert.Equal([firstId, addedId], story.Chapters.Select(chapter => chapter.Id));
        Assert.Equal([0, 1], story.Chapters.Select(chapter => chapter.Position));
        Assert.Null(story.Chapters.Last().Title);
    }

    [Fact]
    public void Should_HoldTheTitle_When_ChapterTitleIsSet()
    {
        var story = TestStories.New();
        var chapterId = story.Chapters.Single().Id;
        var title = new ChapterTitle("The crossing");

        story.SetChapterTitle(chapterId, title);

        Assert.Equal(title, story.Chapters.Single().Title);
    }

    [Fact]
    public void Should_HoldTheLaterTitle_When_ChapterTitleIsSetAgain()
    {
        var story = TestStories.New();
        var chapterId = story.Chapters.Single().Id;
        story.SetChapterTitle(chapterId, new ChapterTitle("The crossing"));
        var title = new ChapterTitle("The far bank");

        story.SetChapterTitle(chapterId, title);

        Assert.Equal(title, story.Chapters.Single().Title);
    }

    [Fact]
    public void Should_HaveNoTitle_When_ChapterTitleIsCleared()
    {
        var story = TestStories.New();
        var chapterId = story.Chapters.Single().Id;
        story.SetChapterTitle(chapterId, new ChapterTitle("The crossing"));

        story.SetChapterTitle(chapterId, null);

        Assert.Null(story.Chapters.Single().Title);
    }

    [Fact]
    public void Should_LeaveTheOtherChaptersAsTheyAre_When_OneChapterTitleIsSet()
    {
        var story = TestStories.New();
        var firstId = story.Chapters.Single().Id;
        var secondId = story.AddChapter();
        var title = new ChapterTitle("The far bank");

        story.SetChapterTitle(secondId, title);

        Assert.Null(story.Chapters.Single(chapter => chapter.Id == firstId).Title);
        Assert.Equal(title, story.Chapters.Single(chapter => chapter.Id == secondId).Title);
    }

    [Fact]
    public void Should_ThrowChapterNotFoundException_When_TitledChapterIsNotInTheStory()
    {
        var story = TestStories.New();

        Assert.Throws<ChapterNotFoundException>(
            () => story.SetChapterTitle(Guid.NewGuid(), new ChapterTitle("The crossing")));

        Assert.Null(story.Chapters.Single().Title);
    }

    [Theory]
    [InlineData(0, 0, new[] { 0, 1, 2 })]
    [InlineData(0, 1, new[] { 1, 0, 2 })]
    [InlineData(0, 2, new[] { 1, 2, 0 })]
    [InlineData(1, 0, new[] { 1, 0, 2 })]
    [InlineData(2, 0, new[] { 2, 0, 1 })]
    [InlineData(2, 1, new[] { 0, 2, 1 })]
    public void Should_ShiftTheOtherChapters_When_ChapterIsMoved(int from, int to, int[] expectedOrder)
    {
        var story = TestStories.New();
        Guid[] ids = [story.Chapters.Single().Id, story.AddChapter(), story.AddChapter()];

        story.MoveChapter(ids[from], to);

        Assert.Equal(expectedOrder.Select(index => ids[index]), story.Chapters.Select(chapter => chapter.Id));
        Assert.Equal([0, 1, 2], story.Chapters.Select(chapter => chapter.Position));
    }

    [Fact]
    public void Should_KeepItsTitle_When_ChapterIsMoved()
    {
        var story = TestStories.New();
        var firstId = story.Chapters.Single().Id;
        story.AddChapter();
        var title = new ChapterTitle("The crossing");
        story.SetChapterTitle(firstId, title);

        story.MoveChapter(firstId, 1);

        var moved = story.Chapters.Last();
        Assert.Equal(firstId, moved.Id);
        Assert.Equal(title, moved.Title);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    [InlineData(int.MaxValue)]
    public void Should_ThrowChapterPositionOutOfRangeException_When_ChapterIsMovedOutsideTheList(int position)
    {
        var story = TestStories.New();
        var firstId = story.Chapters.Single().Id;
        var secondId = story.AddChapter();

        Assert.Throws<ChapterPositionOutOfRangeException>(() => story.MoveChapter(firstId, position));

        Assert.Equal([firstId, secondId], story.Chapters.Select(chapter => chapter.Id));
    }

    [Fact]
    public void Should_ThrowChapterNotFoundException_When_MovedChapterIsNotInTheStory()
    {
        var story = TestStories.New();

        Assert.Throws<ChapterNotFoundException>(() => story.MoveChapter(Guid.NewGuid(), 0));
    }

    [Theory]
    [InlineData(0, new[] { 1, 2 })]
    [InlineData(1, new[] { 0, 2 })]
    [InlineData(2, new[] { 0, 1 })]
    public void Should_CloseTheGap_When_ChapterIsRemoved(int removed, int[] expectedOrder)
    {
        var story = TestStories.New();
        Guid[] ids = [story.Chapters.Single().Id, story.AddChapter(), story.AddChapter()];

        story.RemoveChapter(ids[removed]);

        Assert.Equal(expectedOrder.Select(index => ids[index]), story.Chapters.Select(chapter => chapter.Id));
        Assert.Equal([0, 1], story.Chapters.Select(chapter => chapter.Position));
    }

    [Fact]
    public void Should_HoldOneChapter_When_OneOfTwoChaptersIsRemoved()
    {
        var story = TestStories.New();
        var firstId = story.Chapters.Single().Id;
        var secondId = story.AddChapter();

        story.RemoveChapter(firstId);

        var chapter = Assert.Single(story.Chapters);
        Assert.Equal(secondId, chapter.Id);
        Assert.Equal(0, chapter.Position);
    }

    [Fact]
    public void Should_ThrowStoryWithoutChapterException_When_TheOnlyChapterIsRemoved()
    {
        var story = TestStories.New();
        var chapterId = story.Chapters.Single().Id;

        Assert.Throws<StoryWithoutChapterException>(() => story.RemoveChapter(chapterId));

        Assert.Equal(chapterId, Assert.Single(story.Chapters).Id);
    }

    [Fact]
    public void Should_ThrowChapterNotFoundException_When_RemovedChapterIsNotInTheStory()
    {
        var story = TestStories.New();
        story.AddChapter();

        Assert.Throws<ChapterNotFoundException>(() => story.RemoveChapter(Guid.NewGuid()));

        Assert.Equal(2, story.Chapters.Count);
    }

    [Fact]
    public void Should_ThrowChapterNotFoundException_When_RemovedChapterIsNotInAStoryWithOneChapter()
    {
        var story = TestStories.New();

        Assert.Throws<ChapterNotFoundException>(() => story.RemoveChapter(Guid.NewGuid()));

        Assert.Single(story.Chapters);
    }
}
