namespace Fourthwall.Domain.Scenes;

public sealed class ChoiceNotFoundException : Exception
{
    public ChoiceNotFoundException()
        : base("The scene holds no choice with that id.")
    {
    }
}
