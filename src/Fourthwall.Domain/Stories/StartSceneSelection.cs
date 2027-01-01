using Fourthwall.Domain.Scenes;

namespace Fourthwall.Domain.Stories;

/// <summary>
/// Chooses the scene a story starts at. A story starts only at one of its
/// own scenes, and it knows its start scene by id alone, so it cannot tell.
/// </summary>
public static class StartSceneSelection
{
    public static void SetStartScene(Story story, Scene scene)
    {
        ArgumentNullException.ThrowIfNull(story);
        ArgumentNullException.ThrowIfNull(scene);

        if (scene.StoryId != story.Id)
        {
            throw new StartSceneInAnotherStoryException();
        }

        story.SetStartScene(scene.Id);
    }
}
