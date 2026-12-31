namespace Fourthwall.Domain.Stories;

/// <summary>
/// The title a creator gives a chapter. It is kept as given: surrounding
/// whitespace is not trimmed.
/// </summary>
public sealed record ChapterTitle
{
    public const int MaxLength = 200;

    public ChapterTitle(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BlankChapterTitleException();
        }

        if (value.Length > MaxLength)
        {
            throw new ChapterTitleTooLongException();
        }

        Value = value;
    }

    public string Value { get; }
}
