namespace Fourthwall.Domain.Scenes;

public sealed class ChoiceOnNonChoiceSceneException : Exception
{
    public ChoiceOnNonChoiceSceneException()
        : base("Only a Choice scene holds choices.")
    {
    }
}
