using Fourthwall.Domain.Stories;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Stories;

public class StoryCreationTests
{
    [Fact]
    public void Should_HoldItsIdAndTitle_When_StoryIsCreated()
    {
        var id = Guid.NewGuid();
        var title = new StoryTitle("The salt road");

        var story = new Story(id, title, Guid.NewGuid());

        Assert.Equal(id, story.Id);
        Assert.Equal(title, story.Title);
    }

    [Fact]
    public void Should_MakeTheCreatorTheOwner_When_StoryIsCreated()
    {
        var creatorId = Guid.NewGuid();

        var story = new Story(Guid.NewGuid(), new StoryTitle("The salt road"), creatorId);

        var member = Assert.Single(story.Members);
        Assert.Equal(creatorId, member.CreatorId);
        Assert.Equal(StoryRole.Owner, member.Role);
    }

    [Fact]
    public void Should_HoldOneUntitledChapter_When_StoryIsCreated()
    {
        var story = new Story(Guid.NewGuid(), new StoryTitle("The salt road"), Guid.NewGuid());

        var chapter = Assert.Single(story.Chapters);
        Assert.NotEqual(Guid.Empty, chapter.Id);
        Assert.Null(chapter.Title);
        Assert.Equal(0, chapter.Position);
    }

    [Fact]
    public void Should_GiveEachFirstChapterItsOwnId_When_TwoStoriesAreCreated()
    {
        var first = TestStories.New();
        var second = TestStories.New();

        Assert.NotEqual(Assert.Single(first.Chapters).Id, Assert.Single(second.Chapters).Id);
    }

    [Fact]
    public void Should_HaveNoStartScene_When_StoryIsCreated()
    {
        var story = new Story(Guid.NewGuid(), new StoryTitle("The salt road"), Guid.NewGuid());

        Assert.Null(story.StartSceneId);
    }

    [Fact]
    public void Should_ThrowArgumentNullException_When_StoryIsCreatedWithoutATitle()
    {
        // null! on purpose: the test passes the null that the parameter's type forbids.
        Assert.Throws<ArgumentNullException>(() => new Story(Guid.NewGuid(), null!, Guid.NewGuid()));
    }
}
