namespace Fourthwall.Domain.Stories;

/// <summary>
/// A creator's membership of a story, with the role it gives. The creator's
/// id identifies it within the story. Only its <see cref="Story"/> creates,
/// changes and removes it.
/// </summary>
public sealed class StoryMember
{
    internal StoryMember(Guid creatorId, StoryRole role)
    {
        CreatorId = creatorId;
        Role = role;
    }

    public Guid CreatorId { get; private set; }

    public StoryRole Role { get; private set; }

    internal void ChangeRole(StoryRole role) => Role = role;
}
