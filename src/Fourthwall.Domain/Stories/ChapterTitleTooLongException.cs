namespace Fourthwall.Domain.Stories;

public sealed class ChapterTitleTooLongException : Exception
{
    public ChapterTitleTooLongException()
        : base("A chapter's title cannot be longer than 200 characters.")
    {
    }
}
