namespace Fourthwall.Domain.Scenes;

public sealed class SceneChapterNotInStoryException : Exception
{
    public SceneChapterNotInStoryException()
        : base("A scene belongs only to a chapter of its own story.")
    {
    }
}
