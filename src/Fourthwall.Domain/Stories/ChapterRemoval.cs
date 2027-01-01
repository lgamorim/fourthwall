using Fourthwall.Domain.Scenes;

namespace Fourthwall.Domain.Stories;

/// <summary>
/// Removes a chapter from a story. A chapter is removed only when it is
/// empty, and which scenes belong to it is state the story does not hold.
/// </summary>
public static class ChapterRemoval
{
    /// <summary>
    /// Removes the chapter unless one of the scenes given belongs to it. The
    /// caller gives the scenes that could: the service judges only those.
    /// </summary>
    public static void RemoveChapter(Story story, Guid chapterId, IReadOnlyCollection<Scene> scenes)
    {
        ArgumentNullException.ThrowIfNull(story);
        ArgumentNullException.ThrowIfNull(scenes);

        if (scenes.Any(scene => scene.ChapterId == chapterId))
        {
            throw new ChapterNotEmptyException();
        }

        story.RemoveChapter(chapterId);
    }
}
