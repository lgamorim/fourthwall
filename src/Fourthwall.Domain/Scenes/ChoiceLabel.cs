namespace Fourthwall.Domain.Scenes;

/// <summary>
/// The text a reader sees on a choice. It is kept as given: surrounding
/// whitespace is not trimmed.
/// </summary>
public sealed record ChoiceLabel
{
    public ChoiceLabel(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BlankChoiceLabelException();
        }

        Value = value;
    }

    public string Value { get; }
}
