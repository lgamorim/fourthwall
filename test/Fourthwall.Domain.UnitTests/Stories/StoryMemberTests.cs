using Fourthwall.Domain.Stories;
using Xunit;

namespace Fourthwall.Domain.UnitTests.Stories;

public class StoryMemberTests
{
    private const StoryRole UndefinedRole = (StoryRole)99;

    [Theory]
    [InlineData(StoryRole.Editor)]
    [InlineData(StoryRole.Viewer)]
    public void Should_HoldTheMember_When_MemberIsAdded(StoryRole role)
    {
        var ownerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(ownerId);
        var creatorId = Guid.NewGuid();

        story.AddMember(creatorId, role);

        Assert.Equal([ownerId, creatorId], story.Members.Select(member => member.CreatorId));
        Assert.Equal(role, RoleOf(story, creatorId));
        Assert.Equal(StoryRole.Owner, RoleOf(story, ownerId));
    }

    [Theory]
    [InlineData(StoryRole.Owner)]
    [InlineData(StoryRole.Editor)]
    [InlineData(StoryRole.Viewer)]
    public void Should_ThrowDuplicateStoryMemberException_When_AMemberIsAddedAgain(StoryRole role)
    {
        var story = TestStories.New();
        var creatorId = Guid.NewGuid();
        story.AddMember(creatorId, StoryRole.Viewer);

        Assert.Throws<DuplicateStoryMemberException>(() => story.AddMember(creatorId, role));

        Assert.Equal(2, story.Members.Count);
        Assert.Equal(StoryRole.Viewer, RoleOf(story, creatorId));
    }

    [Theory]
    [InlineData(StoryRole.Owner)]
    [InlineData(StoryRole.Editor)]
    [InlineData(StoryRole.Viewer)]
    public void Should_ThrowDuplicateStoryMemberException_When_TheOwnerIsAddedAgain(StoryRole role)
    {
        var ownerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(ownerId);

        Assert.Throws<DuplicateStoryMemberException>(() => story.AddMember(ownerId, role));

        Assert.Equal(StoryRole.Owner, Assert.Single(story.Members).Role);
    }

    [Fact]
    public void Should_ThrowExactlyOneOwnerException_When_MemberIsAddedAsOwner()
    {
        var story = TestStories.New();

        Assert.Throws<ExactlyOneOwnerException>(() => story.AddMember(Guid.NewGuid(), StoryRole.Owner));

        Assert.Single(story.Members);
    }

    [Fact]
    public void Should_ThrowArgumentOutOfRangeException_When_MemberIsAddedWithAnUndefinedRole()
    {
        var story = TestStories.New();

        Assert.Throws<ArgumentOutOfRangeException>(() => story.AddMember(Guid.NewGuid(), UndefinedRole));

        Assert.Single(story.Members);
    }

    [Theory]
    [InlineData(StoryRole.Editor, StoryRole.Viewer)]
    [InlineData(StoryRole.Viewer, StoryRole.Editor)]
    [InlineData(StoryRole.Editor, StoryRole.Editor)]
    [InlineData(StoryRole.Viewer, StoryRole.Viewer)]
    public void Should_HoldTheNewRole_When_MemberRoleIsChanged(StoryRole from, StoryRole to)
    {
        var story = TestStories.New();
        var creatorId = Guid.NewGuid();
        story.AddMember(creatorId, from);

        story.ChangeMemberRole(creatorId, to);

        Assert.Equal(to, RoleOf(story, creatorId));
    }

    [Theory]
    [InlineData(StoryRole.Editor)]
    [InlineData(StoryRole.Viewer)]
    public void Should_ThrowExactlyOneOwnerException_When_MemberRoleIsChangedToOwner(StoryRole from)
    {
        var ownerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(ownerId);
        var creatorId = Guid.NewGuid();
        story.AddMember(creatorId, from);

        Assert.Throws<ExactlyOneOwnerException>(() => story.ChangeMemberRole(creatorId, StoryRole.Owner));

        Assert.Equal(from, RoleOf(story, creatorId));
        Assert.Equal(StoryRole.Owner, RoleOf(story, ownerId));
    }

    [Theory]
    [InlineData(StoryRole.Owner)]
    [InlineData(StoryRole.Editor)]
    [InlineData(StoryRole.Viewer)]
    public void Should_ThrowExactlyOneOwnerException_When_TheOwnerRoleIsChanged(StoryRole to)
    {
        var ownerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(ownerId);

        Assert.Throws<ExactlyOneOwnerException>(() => story.ChangeMemberRole(ownerId, to));

        Assert.Equal(StoryRole.Owner, RoleOf(story, ownerId));
    }

    [Fact]
    public void Should_ThrowStoryMemberNotFoundException_When_ChangedMemberIsNotInTheStory()
    {
        var story = TestStories.New();

        Assert.Throws<StoryMemberNotFoundException>(
            () => story.ChangeMemberRole(Guid.NewGuid(), StoryRole.Editor));

        Assert.Single(story.Members);
    }

    [Fact]
    public void Should_ThrowArgumentOutOfRangeException_When_MemberRoleIsChangedToAnUndefinedRole()
    {
        var story = TestStories.New();
        var creatorId = Guid.NewGuid();
        story.AddMember(creatorId, StoryRole.Editor);

        Assert.Throws<ArgumentOutOfRangeException>(() => story.ChangeMemberRole(creatorId, UndefinedRole));

        Assert.Equal(StoryRole.Editor, RoleOf(story, creatorId));
    }

    [Theory]
    [InlineData(StoryRole.Editor)]
    [InlineData(StoryRole.Viewer)]
    public void Should_NoLongerHoldTheMember_When_MemberIsRemoved(StoryRole role)
    {
        var ownerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(ownerId);
        var creatorId = Guid.NewGuid();
        story.AddMember(creatorId, role);

        story.RemoveMember(creatorId);

        Assert.Equal(ownerId, Assert.Single(story.Members).CreatorId);
    }

    [Fact]
    public void Should_HoldTheMemberAgain_When_ARemovedMemberIsAdded()
    {
        var story = TestStories.New();
        var creatorId = Guid.NewGuid();
        story.AddMember(creatorId, StoryRole.Editor);
        story.RemoveMember(creatorId);

        story.AddMember(creatorId, StoryRole.Viewer);

        Assert.Equal(StoryRole.Viewer, RoleOf(story, creatorId));
    }

    [Fact]
    public void Should_ThrowExactlyOneOwnerException_When_TheOwnerIsRemoved()
    {
        var ownerId = Guid.NewGuid();
        var story = TestStories.OwnedBy(ownerId);
        story.AddMember(Guid.NewGuid(), StoryRole.Editor);

        Assert.Throws<ExactlyOneOwnerException>(() => story.RemoveMember(ownerId));

        Assert.Equal(2, story.Members.Count);
        Assert.Equal(StoryRole.Owner, RoleOf(story, ownerId));
    }

    [Fact]
    public void Should_ThrowStoryMemberNotFoundException_When_RemovedMemberIsNotInTheStory()
    {
        var story = TestStories.New();

        Assert.Throws<StoryMemberNotFoundException>(() => story.RemoveMember(Guid.NewGuid()));

        Assert.Single(story.Members);
    }

    private static StoryRole RoleOf(Story story, Guid creatorId) =>
        story.Members.Single(member => member.CreatorId == creatorId).Role;
}
