namespace Fourthwall.Domain.Scenes;

/// <summary>
/// How a story stops at an Ending scene. Death and Victory carry no label;
/// Other is named by its label.
/// </summary>
public sealed record EndingOutcome
{
    public EndingOutcome(EndingOutcomeKind kind, string? label)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "The outcome kind is not defined.");
        }

        if (kind == EndingOutcomeKind.Other)
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                throw new MissingOutcomeLabelException();
            }
        }
        else if (label is not null)
        {
            throw new UnexpectedOutcomeLabelException();
        }

        Kind = kind;
        Label = label;
    }

    public EndingOutcomeKind Kind { get; }

    public string? Label { get; }
}
