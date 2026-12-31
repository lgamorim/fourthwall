using Fourthwall.Domain.Stories;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Stories;

public class StoryOwnershipTests
{
    [Theory]
    [InlineData(StoryRole.Editor)]
    [InlineData(StoryRole.Viewer)]
    public void Should_MakeTheMemberTheOwnerAndTheFormerOwnerAnEditor_When_OwnershipIsTransferred(StoryRole role)
    {
        var formerOwnerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(formerOwnerId);
        var newOwnerId = Guid.NewGuid();
        story.AddMember(newOwnerId, role);

        story.TransferOwnership(newOwnerId);

        Assert.Equal(StoryRole.Owner, RoleOf(story, newOwnerId));
        Assert.Equal(StoryRole.Editor, RoleOf(story, formerOwnerId));
        Assert.Equal(2, story.Members.Count);
    }

    [Fact]
    public void Should_LeaveTheOtherMembersAsTheyAre_When_OwnershipIsTransferred()
    {
        var story = TestStories.New();
        var newOwnerId = Guid.NewGuid();
        var viewerId = Guid.NewGuid();
        var editorId = Guid.NewGuid();
        story.AddMember(newOwnerId, StoryRole.Editor);
        story.AddMember(viewerId, StoryRole.Viewer);
        story.AddMember(editorId, StoryRole.Editor);

        story.TransferOwnership(newOwnerId);

        Assert.Equal(StoryRole.Viewer, RoleOf(story, viewerId));
        Assert.Equal(StoryRole.Editor, RoleOf(story, editorId));
        Assert.Single(story.Members, member => member.Role == StoryRole.Owner);
    }

    [Fact]
    public void Should_ChangeNothing_When_OwnershipIsTransferredToTheOwner()
    {
        var ownerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(ownerId);
        var editorId = Guid.NewGuid();
        story.AddMember(editorId, StoryRole.Editor);

        story.TransferOwnership(ownerId);

        Assert.Equal(StoryRole.Owner, RoleOf(story, ownerId));
        Assert.Equal(StoryRole.Editor, RoleOf(story, editorId));
    }

    [Fact]
    public void Should_ThrowStoryMemberNotFoundException_When_NewOwnerIsNotAMember()
    {
        var ownerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(ownerId);

        Assert.Throws<StoryMemberNotFoundException>(() => story.TransferOwnership(Guid.NewGuid()));

        Assert.Equal(StoryRole.Owner, Assert.Single(story.Members).Role);
    }

    [Fact]
    public void Should_HoldTheFirstOwnerAgain_When_OwnershipIsTransferredBack()
    {
        var firstOwnerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(firstOwnerId);
        var secondOwnerId = Guid.NewGuid();
        story.AddMember(secondOwnerId, StoryRole.Viewer);
        story.TransferOwnership(secondOwnerId);

        story.TransferOwnership(firstOwnerId);

        Assert.Equal(StoryRole.Owner, RoleOf(story, firstOwnerId));
        Assert.Equal(StoryRole.Editor, RoleOf(story, secondOwnerId));
    }

    [Fact]
    public void Should_RemoveTheFormerOwner_When_OwnershipWasTransferred()
    {
        var formerOwnerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(formerOwnerId);
        var newOwnerId = Guid.NewGuid();
        story.AddMember(newOwnerId, StoryRole.Editor);
        story.TransferOwnership(newOwnerId);

        story.RemoveMember(formerOwnerId);

        Assert.Equal(newOwnerId, Assert.Single(story.Members).CreatorId);
    }

    [Fact]
    public void Should_ThrowExactlyOneOwnerException_When_TheNewOwnerIsRemoved()
    {
        var story = TestStories.New();
        var newOwnerId = Guid.NewGuid();
        story.AddMember(newOwnerId, StoryRole.Editor);
        story.TransferOwnership(newOwnerId);

        Assert.Throws<ExactlyOneOwnerException>(() => story.RemoveMember(newOwnerId));

        Assert.Equal(StoryRole.Owner, RoleOf(story, newOwnerId));
    }

    private static StoryRole RoleOf(Story story, Guid creatorId) =>
        story.Members.Single(member => member.CreatorId == creatorId).Role;
}
