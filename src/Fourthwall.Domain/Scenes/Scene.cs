namespace Fourthwall.Domain.Scenes;

/// <summary>
/// One scene of a story, with the transitions that leave it. A scene enforces
/// its shape: only a Choice scene holds choices, only a Linear scene has a
/// follow-up, and an Ending has an outcome and no way out. Whether it is
/// complete is validation's question, not the scene's.
/// </summary>
/// <remarks>
/// Two rules the scene cannot judge alone, since it knows other aggregates
/// by id: that a target is a scene of the same story, which
/// <see cref="SceneLinking"/> enforces, and that its chapter is a chapter of
/// its story, which <see cref="SceneChapterAssignment"/> enforces. The
/// constructor and the members that set a target or the chapter are internal,
/// so code outside the Domain goes through those services.
/// </remarks>
public sealed class Scene
{
    private readonly List<Choice> _choices = [];

    /// <summary>Creates a Choice scene with no choices and no content.</summary>
    internal Scene(Guid id, Guid storyId, Guid chapterId)
    {
        Id = id;
        StoryId = storyId;
        ChapterId = chapterId;
        Kind = SceneKind.Choice;
        Text = string.Empty;
    }

    public Guid Id { get; private set; }

    public Guid StoryId { get; private set; }

    public Guid ChapterId { get; private set; }

    public SceneKind Kind { get; private set; }

    public SceneTitle? Title { get; private set; }

    public string Text { get; private set; }

    public ImageReference? Image { get; private set; }

    public EndingOutcome? Outcome { get; private set; }

    public Guid? FollowUpSceneId { get; private set; }

    /// <summary>The choices, in the order the reader sees them.</summary>
    public IReadOnlyCollection<Choice> Choices => _choices.AsReadOnly();

    /// <summary>Sets the title, or clears it when given <see langword="null"/>.</summary>
    public void SetTitle(SceneTitle? title) => Title = title;

    public void SetText(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        Text = text;
    }

    internal void MoveToChapter(Guid chapterId) => ChapterId = chapterId;

    /// <summary>
    /// Changes the kind and discards what the new kind cannot carry: the
    /// choices, the follow-up, the outcome. An Ending takes its outcome here,
    /// and giving an Ending the kind Ending again replaces its outcome.
    /// </summary>
    public void ChangeKind(SceneKind kind, EndingOutcome? outcome)
    {
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "The scene kind is not defined.");
        }

        if (kind == SceneKind.Ending && outcome is null)
        {
            throw new EndingWithoutOutcomeException();
        }

        if (kind != SceneKind.Ending && outcome is not null)
        {
            throw new OutcomeOnNonEndingSceneException();
        }

        if (kind != SceneKind.Choice)
        {
            _choices.Clear();
        }

        if (kind != SceneKind.Linear)
        {
            FollowUpSceneId = null;
        }

        Kind = kind;
        Outcome = outcome;
    }

    internal void SetFollowUp(Guid targetSceneId)
    {
        if (Kind != SceneKind.Linear)
        {
            throw new FollowUpOnNonLinearSceneException();
        }

        FollowUpSceneId = targetSceneId;
    }

    public void ClearFollowUp() => FollowUpSceneId = null;

    public void AttachImage(ImageReference image)
    {
        ArgumentNullException.ThrowIfNull(image);

        Image = image;
    }

    public void ClearImage() => Image = null;

    /// <summary>Adds a choice after the others and returns its id.</summary>
    internal Guid AddChoice(ChoiceLabel label, Guid targetSceneId)
    {
        ArgumentNullException.ThrowIfNull(label);

        if (Kind != SceneKind.Choice)
        {
            throw new ChoiceOnNonChoiceSceneException();
        }

        var choice = new Choice(Guid.NewGuid(), label, targetSceneId, _choices.Count);
        _choices.Add(choice);

        return choice.Id;
    }

    public void RelabelChoice(Guid choiceId, ChoiceLabel label)
    {
        ArgumentNullException.ThrowIfNull(label);

        FindChoice(choiceId).Relabel(label);
    }

    internal void RetargetChoice(Guid choiceId, Guid targetSceneId) =>
        FindChoice(choiceId).Retarget(targetSceneId);

    /// <summary>
    /// Moves a choice to a zero-based position in the order the reader sees.
    /// The choices between its old and its new place shift by one.
    /// </summary>
    public void MoveChoice(Guid choiceId, int position)
    {
        var choice = FindChoice(choiceId);

        if (position < 0 || position >= _choices.Count)
        {
            throw new ChoicePositionOutOfRangeException();
        }

        _choices.Remove(choice);
        _choices.Insert(position, choice);
        RenumberChoices();
    }

    public void RemoveChoice(Guid choiceId)
    {
        _choices.Remove(FindChoice(choiceId));
        RenumberChoices();
    }

    private Choice FindChoice(Guid choiceId) =>
        _choices.Find(choice => choice.Id == choiceId) ?? throw new ChoiceNotFoundException();

    private void RenumberChoices()
    {
        for (var position = 0; position < _choices.Count; position++)
        {
            _choices[position].MoveTo(position);
        }
    }
}
