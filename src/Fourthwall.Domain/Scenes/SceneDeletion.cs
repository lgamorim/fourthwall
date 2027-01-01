using Fourthwall.Domain.Stories;

namespace Fourthwall.Domain.Scenes;

/// <summary>
/// Takes a scene that is being deleted out of the aggregates that refer to
/// it, so that none is left leading to a scene that is gone. Deleting the
/// scene itself is the caller's.
/// </summary>
public static class SceneDeletion
{
    /// <summary>
    /// Removes every choice and clears every follow-up that leads to the scene
    /// from the scenes given, and clears the story's start scene if the scene
    /// was the start. The caller gives the scenes that lead to it: the service
    /// changes only those.
    /// </summary>
    public static void RemoveReferences(Scene scene, Story story, IReadOnlyCollection<Scene> scenes)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(story);
        ArgumentNullException.ThrowIfNull(scenes);

        foreach (var other in scenes)
        {
            // The ids are copied first: removing a choice changes the collection being read.
            var choiceIds = other.Choices
                .Where(choice => choice.TargetSceneId == scene.Id)
                .Select(choice => choice.Id)
                .ToList();

            foreach (var choiceId in choiceIds)
            {
                other.RemoveChoice(choiceId);
            }

            if (other.FollowUpSceneId == scene.Id)
            {
                other.ClearFollowUp();
            }
        }

        if (story.StartSceneId == scene.Id)
        {
            story.ClearStartScene();
        }
    }
}
