namespace Fourthwall.Domain.Scenes;

public sealed class EndingWithoutOutcomeException : Exception
{
    public EndingWithoutOutcomeException()
        : base("An Ending scene needs an outcome.")
    {
    }
}
