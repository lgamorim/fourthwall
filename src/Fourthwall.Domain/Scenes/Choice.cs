namespace Fourthwall.Domain.Scenes;

/// <summary>
/// One of the ways out of a Choice scene. Only its <see cref="Scene"/>
/// creates, changes and removes it.
/// </summary>
public sealed class Choice
{
    internal Choice(Guid id, ChoiceLabel label, Guid targetSceneId, int position)
    {
        Id = id;
        Label = label;
        TargetSceneId = targetSceneId;
        Position = position;
    }

    public Guid Id { get; private set; }

    public ChoiceLabel Label { get; private set; }

    public Guid TargetSceneId { get; private set; }

    /// <summary>Its zero-based place in the order the reader sees.</summary>
    public int Position { get; private set; }

    internal void Relabel(ChoiceLabel label) => Label = label;

    internal void Retarget(Guid targetSceneId) => TargetSceneId = targetSceneId;

    internal void MoveTo(int position) => Position = position;
}
