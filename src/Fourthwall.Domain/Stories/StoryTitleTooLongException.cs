namespace Fourthwall.Domain.Stories;

public sealed class StoryTitleTooLongException : Exception
{
    public StoryTitleTooLongException()
        : base("A story's title cannot be longer than 200 characters.")
    {
    }
}
