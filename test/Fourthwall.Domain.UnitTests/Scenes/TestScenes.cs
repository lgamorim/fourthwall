using Fourthwall.Domain.Scenes;

namespace Fourthwall.Domain.UnitTests.Scenes;

/// <summary>
/// Builds a scene of each kind through the constructor and the methods
/// production code calls.
/// </summary>
internal static class TestScenes
{
    public static Scene Choice() => new(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());

    public static Scene Linear()
    {
        var scene = Choice();
        scene.ChangeKind(SceneKind.Linear, null);
        return scene;
    }

    public static Scene Ending()
    {
        var scene = Choice();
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
