namespace Fourthwall.Domain.Stories;

public sealed class StoryMemberNotFoundException : Exception
{
    public StoryMemberNotFoundException()
        : base("That creator is not a member of the story.")
    {
    }
}
