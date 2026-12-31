namespace Fourthwall.Domain.Scenes;

public sealed class SceneTitleTooLongException : Exception
{
    public SceneTitleTooLongException()
        : base("A scene's title cannot be longer than 200 characters.")
    {
    }
}
