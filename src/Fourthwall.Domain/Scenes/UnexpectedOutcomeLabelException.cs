namespace Fourthwall.Domain.Scenes;

public sealed class UnexpectedOutcomeLabelException : Exception
{
    public UnexpectedOutcomeLabelException()
        : base("Only an ending whose outcome is Other has a label.")
    {
    }
}
