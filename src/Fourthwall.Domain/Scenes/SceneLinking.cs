namespace Fourthwall.Domain.Scenes;

/// <summary>
/// Links a scene to another scene. A choice or a follow-up leads only to a
/// scene of the same story, which neither scene can tell alone. A scene may
/// lead back to itself.
/// </summary>
public static class SceneLinking
{
    /// <summary>Adds a choice that leads to the target and returns its id.</summary>
    public static Guid AddChoice(Scene scene, ChoiceLabel label, Scene target)
    {
        EnsureSameStory(scene, target);

        return scene.AddChoice(label, target.Id);
    }

    public static void RetargetChoice(Scene scene, Guid choiceId, Scene target)
    {
        EnsureSameStory(scene, target);

        scene.RetargetChoice(choiceId, target.Id);
    }

    public static void SetFollowUp(Scene scene, Scene target)
    {
        EnsureSameStory(scene, target);

        scene.SetFollowUp(target.Id);
    }

    private static void EnsureSameStory(Scene scene, Scene target)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(target);

        if (target.StoryId != scene.StoryId)
        {
            throw new TransitionTargetInAnotherStoryException();
        }
    }
}
