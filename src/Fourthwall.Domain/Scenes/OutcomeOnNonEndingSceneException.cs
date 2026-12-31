namespace Fourthwall.Domain.Scenes;

public sealed class OutcomeOnNonEndingSceneException : Exception
{
    public OutcomeOnNonEndingSceneException()
        : base("Only an Ending scene has an outcome.")
    {
    }
}
