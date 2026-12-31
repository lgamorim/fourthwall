namespace Fourthwall.Domain.Stories;

public sealed class DuplicateStoryMemberException : Exception
{
    public DuplicateStoryMemberException()
        : base("That creator is already a member of the story.")
    {
    }
}
