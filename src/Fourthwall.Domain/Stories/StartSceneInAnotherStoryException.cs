namespace Fourthwall.Domain.Stories;

public sealed class StartSceneInAnotherStoryException : Exception
{
    public StartSceneInAnotherStoryException()
        : base("A story starts only at one of its own scenes.")
    {
    }
}
