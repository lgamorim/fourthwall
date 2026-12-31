namespace Fourthwall.Domain.Stories;

/// <summary>
/// The title of a story. It is kept as given: surrounding whitespace is not
/// trimmed.
/// </summary>
public sealed record StoryTitle
{
    public const int MaxLength = 200;

    public StoryTitle(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BlankStoryTitleException();
        }

        if (value.Length > MaxLength)
        {
            throw new StoryTitleTooLongException();
        }

        Value = value;
    }

    public string Value { get; }
}
