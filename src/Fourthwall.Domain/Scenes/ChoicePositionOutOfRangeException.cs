namespace Fourthwall.Domain.Scenes;

public sealed class ChoicePositionOutOfRangeException : Exception
{
    public ChoicePositionOutOfRangeException()
        : base("A choice's position must be a place in the scene's list of choices.")
    {
    }
}
