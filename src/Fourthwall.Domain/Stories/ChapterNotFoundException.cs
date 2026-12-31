namespace Fourthwall.Domain.Stories;

public sealed class ChapterNotFoundException : Exception
{
    public ChapterNotFoundException()
        : base("The story holds no chapter with that id.")
    {
    }
}
