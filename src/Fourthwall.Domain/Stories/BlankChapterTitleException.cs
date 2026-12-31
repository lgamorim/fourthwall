namespace Fourthwall.Domain.Stories;

public sealed class BlankChapterTitleException : Exception
{
    public BlankChapterTitleException()
        : base("A chapter's title cannot be blank.")
    {
    }
}
