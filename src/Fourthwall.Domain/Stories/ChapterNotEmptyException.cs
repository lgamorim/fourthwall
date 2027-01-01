namespace Fourthwall.Domain.Stories;

public sealed class ChapterNotEmptyException : Exception
{
    public ChapterNotEmptyException()
        : base("A chapter is removed only when no scene belongs to it.")
    {
    }
}
