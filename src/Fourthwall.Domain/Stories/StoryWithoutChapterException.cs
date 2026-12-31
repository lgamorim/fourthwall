namespace Fourthwall.Domain.Stories;

public sealed class StoryWithoutChapterException : Exception
{
    public StoryWithoutChapterException()
        : base("A story cannot be left without a chapter.")
    {
    }
}
