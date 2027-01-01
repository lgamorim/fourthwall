namespace Fourthwall.Domain.Scenes;

public sealed class TransitionTargetInAnotherStoryException : Exception
{
    public TransitionTargetInAnotherStoryException()
        : base("A choice or a follow-up leads only to a scene of the same story.")
    {
    }
}
