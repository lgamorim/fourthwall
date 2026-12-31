namespace Fourthwall.Domain.Scenes;

public sealed class BlankSceneTitleException : Exception
{
    public BlankSceneTitleException()
        : base("A scene's title cannot be blank.")
    {
    }
}
