namespace Fourthwall.Domain.Stories;

public sealed class ChapterPositionOutOfRangeException : Exception
{
    public ChapterPositionOutOfRangeException()
        : base("A chapter can only be moved to a position the story's chapters already occupy.")
    {
    }
}
