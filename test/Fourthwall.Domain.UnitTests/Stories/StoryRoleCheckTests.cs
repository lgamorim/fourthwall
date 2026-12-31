using Fourthwall.Domain.Stories;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Stories;

public class StoryRoleCheckTests
{
    [Fact]
    public void Should_AllowEditing_When_CreatorIsTheOwner()
    {
        var ownerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(ownerId);

        var exception = Record.Exception(() => story.EnsureCanEdit(ownerId));

        Assert.Null(exception);
    }

    [Fact]
    public void Should_AllowEditing_When_CreatorIsAnEditor()
    {
        var story = TestStories.New();
        var editorId = Guid.NewGuid();
        story.AddMember(editorId, StoryRole.Editor);

        var exception = Record.Exception(() => story.EnsureCanEdit(editorId));

        Assert.Null(exception);
    }

    [Fact]
    public void Should_ThrowStoryEditNotPermittedException_When_CreatorIsAViewer()
    {
        var story = TestStories.New();
        var viewerId = Guid.NewGuid();
        story.AddMember(viewerId, StoryRole.Viewer);

        Assert.Throws<StoryEditNotPermittedException>(() => story.EnsureCanEdit(viewerId));
    }

    [Fact]
    public void Should_ThrowStoryEditNotPermittedException_When_CreatorIsNotAMember()
    {
        var story = TestStories.New();

        Assert.Throws<StoryEditNotPermittedException>(() => story.EnsureCanEdit(Guid.NewGuid()));
    }

    [Fact]
    public void Should_ThrowStoryEditNotPermittedException_When_AnEditorHasBecomeAViewer()
    {
        var story = TestStories.New();
        var creatorId = Guid.NewGuid();
        story.AddMember(creatorId, StoryRole.Editor);
        story.ChangeMemberRole(creatorId, StoryRole.Viewer);

        Assert.Throws<StoryEditNotPermittedException>(() => story.EnsureCanEdit(creatorId));
    }

    [Fact]
    public void Should_ThrowStoryEditNotPermittedException_When_AnEditorHasBeenRemoved()
    {
        var story = TestStories.New();
        var creatorId = Guid.NewGuid();
        story.AddMember(creatorId, StoryRole.Editor);
        story.RemoveMember(creatorId);

        Assert.Throws<StoryEditNotPermittedException>(() => story.EnsureCanEdit(creatorId));
    }

    [Fact]
    public void Should_AllowManagingMembers_When_CreatorIsTheOwner()
    {
        var ownerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(ownerId);

        var exception = Record.Exception(() => story.EnsureCanManageMembers(ownerId));

        Assert.Null(exception);
    }

    [Theory]
    [InlineData(StoryRole.Editor)]
    [InlineData(StoryRole.Viewer)]
    public void Should_ThrowMemberManagementNotPermittedException_When_CreatorIsNotTheOwner(StoryRole role)
    {
        var story = TestStories.New();
        var creatorId = Guid.NewGuid();
        story.AddMember(creatorId, role);

        Assert.Throws<MemberManagementNotPermittedException>(() => story.EnsureCanManageMembers(creatorId));
    }

    [Fact]
    public void Should_ThrowMemberManagementNotPermittedException_When_CreatorIsNotAMember()
    {
        var story = TestStories.New();

        Assert.Throws<MemberManagementNotPermittedException>(
            () => story.EnsureCanManageMembers(Guid.NewGuid()));
    }

    [Fact]
    public void Should_AllowTheNewOwnerToManageMembers_When_OwnershipWasTransferred()
    {
        var story = TestStories.New();
        var newOwnerId = Guid.NewGuid();
        story.AddMember(newOwnerId, StoryRole.Viewer);
        story.TransferOwnership(newOwnerId);

        var exception = Record.Exception(() => story.EnsureCanManageMembers(newOwnerId));

        Assert.Null(exception);
    }

    [Fact]
    public void Should_LetTheFormerOwnerEditButNotManageMembers_When_OwnershipWasTransferred()
    {
        var formerOwnerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(formerOwnerId);
        var newOwnerId = Guid.NewGuid();
        story.AddMember(newOwnerId, StoryRole.Editor);
        story.TransferOwnership(newOwnerId);

        var exception = Record.Exception(() => story.EnsureCanEdit(formerOwnerId));

        Assert.Null(exception);
        Assert.Throws<MemberManagementNotPermittedException>(
            () => story.EnsureCanManageMembers(formerOwnerId));
    }
}
