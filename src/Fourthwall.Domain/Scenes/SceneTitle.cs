namespace Fourthwall.Domain.Scenes;

/// <summary>
/// The title a creator gives a scene. It is kept as given: surrounding
/// whitespace is not trimmed.
/// </summary>
public sealed record SceneTitle
{
    public const int MaxLength = 200;

    public SceneTitle(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new BlankSceneTitleException();
        }

        if (value.Length > MaxLength)
        {
            throw new SceneTitleTooLongException();
        }

        Value = value;
    }

    public string Value { get; }
}
