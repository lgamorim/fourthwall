using Fourthwall.Domain.Scenes;

namespace Fourthwall.Domain.UnitTests.Scenes;

/// <summary>
/// Builds a scene of each kind through the constructor and the methods
/// production code calls, in a story of its own or in the story given.
/// </summary>
internal static class TestScenes
{
    public static Scene Choice() => Choice(Guid.NewGuid());

    public static Scene Choice(Guid storyId) => new(Guid.NewGuid(), storyId, Guid.NewGuid());

    public static Scene Linear() => Linear(Guid.NewGuid());

    public static Scene Linear(Guid storyId)
    {
        var scene = Choice(storyId);
        scene.ChangeKind(SceneKind.Linear, null);
        return scene;
    }

    public static Scene Ending() => Ending(Guid.NewGuid());

    public static Scene Ending(Guid storyId)
    {
        var scene = Choice(storyId);
        scene.ChangeKind(SceneKind.Ending, new EndingOutcome(EndingOutcomeKind.Death, null));
        return scene;
    }

    public static Scene OfKind(SceneKind kind) => kind switch
    {
        SceneKind.Choice => Choice(),
        SceneKind.Linear => Linear(),
        SceneKind.Ending => Ending(),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "The scene kind is not defined."),
    };
}
