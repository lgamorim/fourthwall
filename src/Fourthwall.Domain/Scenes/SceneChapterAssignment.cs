using Fourthwall.Domain.Stories;

namespace Fourthwall.Domain.Scenes;

/// <summary>
/// Puts a scene in a chapter, when it is created and when it is moved. A
/// scene belongs only to a chapter of its own story, and it knows its chapter
/// by id alone, so it cannot tell.
/// </summary>
public static class SceneChapterAssignment
{
    /// <summary>
    /// Creates a scene of the story in one of its chapters: a Choice scene
    /// with no choices and no content. The caller gives it its id.
    /// </summary>
    public static Scene CreateScene(Guid id, Story story, Guid chapterId)
    {
        ArgumentNullException.ThrowIfNull(story);

        EnsureHoldsChapter(story, chapterId);

        return new Scene(id, story.Id, chapterId);
    }

    /// <summary>
    /// Moves a scene to a chapter of its story. The story given must be the
    /// scene's own: a chapter of any other story is not one of its story.
    /// </summary>
    public static void MoveToChapter(Scene scene, Story story, Guid chapterId)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(story);

        if (scene.StoryId != story.Id)
        {
            throw new SceneChapterNotInStoryException();
        }

        EnsureHoldsChapter(story, chapterId);

        scene.MoveToChapter(chapterId);
    }

    private static void EnsureHoldsChapter(Story story, Guid chapterId)
    {
        if (!story.Chapters.Any(chapter => chapter.Id == chapterId))
        {
            throw new SceneChapterNotInStoryException();
        }
    }
}
