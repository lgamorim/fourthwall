namespace Fourthwall.Domain.Scenes;

public sealed class MissingOutcomeLabelException : Exception
{
    public MissingOutcomeLabelException()
        : base("An ending whose outcome is Other needs a label.")
    {
    }
}
