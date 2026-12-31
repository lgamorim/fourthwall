namespace Fourthwall.Domain.Stories;

public sealed class BlankStoryTitleException : Exception
{
    public BlankStoryTitleException()
        : base("A story's title cannot be blank.")
    {
    }
}
