namespace Fourthwall.Domain.Stories;

/// <summary>
/// One chapter of a story. Only its <see cref="Story"/> creates, changes and
/// removes it.
/// </summary>
public sealed class Chapter
{
    internal Chapter(Guid id, int position)
    {
        Id = id;
        Position = position;
    }

    public Guid Id { get; private set; }

    public ChapterTitle? Title { get; private set; }

    /// <summary>
    /// Its zero-based place in the order the reader sees. The number a
    /// chapter is shown with is this place plus one, and is not stored.
    /// </summary>
    public int Position { get; private set; }

    internal void SetTitle(ChapterTitle? title) => Title = title;

    internal void MoveTo(int position) => Position = position;
}
