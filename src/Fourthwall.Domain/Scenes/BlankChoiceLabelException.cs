namespace Fourthwall.Domain.Scenes;

public sealed class BlankChoiceLabelException : Exception
{
    public BlankChoiceLabelException()
        : base("A choice's label cannot be blank.")
    {
    }
}
