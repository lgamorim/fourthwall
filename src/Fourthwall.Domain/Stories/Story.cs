namespace Fourthwall.Domain.Stories;

/// <summary>
/// A story: its title, its start scene, its chapters and its members. Its
/// scenes are aggregates of their own and refer to it by id.
/// </summary>
/// <remarks>
/// Two rules the story cannot judge alone, since its scenes are not its
/// state: that its start scene is one of its own scenes, which
/// <see cref="StartSceneSelection"/> enforces, and that a chapter is removed
/// only when it is empty, which <see cref="ChapterRemoval"/> enforces. The
/// members that set the start scene and remove a chapter are internal, so
/// code outside the Domain goes through those services.
/// </remarks>
public sealed class Story
{
    private readonly List<Chapter> _chapters = [];
    private readonly List<StoryMember> _members = [];

    /// <summary>
    /// Creates a story with one untitled chapter, whose only member is the
    /// creator, as its Owner.
    /// </summary>
    public Story(Guid id, StoryTitle title, Guid creatorId)
    {
        ArgumentNullException.ThrowIfNull(title);

        Id = id;
        Title = title;
        _chapters.Add(new Chapter(Guid.NewGuid(), 0));
        _members.Add(new StoryMember(creatorId, StoryRole.Owner));
    }

    public Guid Id { get; private set; }

    public StoryTitle Title { get; private set; }

    public Guid? StartSceneId { get; private set; }

    /// <summary>The chapters, in the order the reader sees them.</summary>
    public IReadOnlyCollection<Chapter> Chapters => _chapters.AsReadOnly();

    public IReadOnlyCollection<StoryMember> Members => _members.AsReadOnly();

    public void Rename(StoryTitle title)
    {
        ArgumentNullException.ThrowIfNull(title);

        Title = title;
    }

    internal void SetStartScene(Guid sceneId) => StartSceneId = sceneId;

    public void ClearStartScene() => StartSceneId = null;

    /// <summary>Adds an untitled chapter after the others and returns its id.</summary>
    public Guid AddChapter()
    {
        var chapter = new Chapter(Guid.NewGuid(), _chapters.Count);
        _chapters.Add(chapter);

        return chapter.Id;
    }

    /// <summary>Sets a chapter's title, or clears it when given <see langword="null"/>.</summary>
    public void SetChapterTitle(Guid chapterId, ChapterTitle? title) =>
        FindChapter(chapterId).SetTitle(title);

    /// <summary>
    /// Moves a chapter to a zero-based position in the order the reader sees.
    /// The chapters between its old and its new place shift by one.
    /// </summary>
    public void MoveChapter(Guid chapterId, int position)
    {
        var chapter = FindChapter(chapterId);

        if (position < 0 || position >= _chapters.Count)
        {
            throw new ChapterPositionOutOfRangeException();
        }

        _chapters.Remove(chapter);
        _chapters.Insert(position, chapter);
        RenumberChapters();
    }

    /// <summary>
    /// Removes a chapter. That no scene belongs to it is a rule across
    /// aggregates, which this root cannot see and <see cref="ChapterRemoval"/>
    /// enforces.
    /// </summary>
    internal void RemoveChapter(Guid chapterId)
    {
        var chapter = FindChapter(chapterId);

        if (_chapters.Count == 1)
        {
            throw new StoryWithoutChapterException();
        }

        _chapters.Remove(chapter);
        RenumberChapters();
    }

    /// <summary>
    /// Adds a creator as an Editor or a Viewer. A story gets another Owner
    /// only through <see cref="TransferOwnership"/>.
    /// </summary>
    public void AddMember(Guid creatorId, StoryRole role)
    {
        EnsureDefined(role);

        if (_members.Exists(member => member.CreatorId == creatorId))
        {
            throw new DuplicateStoryMemberException();
        }

        if (role == StoryRole.Owner)
        {
            throw new ExactlyOneOwnerException();
        }

        _members.Add(new StoryMember(creatorId, role));
    }

    /// <summary>
    /// Changes a member's role between Editor and Viewer. The Owner's role
    /// does not change here, and no member becomes the Owner here.
    /// </summary>
    public void ChangeMemberRole(Guid creatorId, StoryRole role)
    {
        EnsureDefined(role);

        var member = FindMember(creatorId);

        if (member.Role == StoryRole.Owner || role == StoryRole.Owner)
        {
            throw new ExactlyOneOwnerException();
        }

        member.ChangeRole(role);
    }

    public void RemoveMember(Guid creatorId)
    {
        var member = FindMember(creatorId);

        if (member.Role == StoryRole.Owner)
        {
            throw new ExactlyOneOwnerException();
        }

        _members.Remove(member);
    }

    /// <summary>
    /// Makes a member the Owner. The former Owner stays a member, as an
    /// Editor. Transferring to the Owner changes nothing.
    /// </summary>
    public void TransferOwnership(Guid newOwnerId)
    {
        var newOwner = FindMember(newOwnerId);

        if (newOwner.Role == StoryRole.Owner)
        {
            return;
        }

        _members.Single(member => member.Role == StoryRole.Owner).ChangeRole(StoryRole.Editor);
        newOwner.ChangeRole(StoryRole.Owner);
    }

    /// <summary>
    /// Refuses a creator who may not change the story or what belongs to it:
    /// anyone but its Owner and its Editors. A command asks this before it
    /// changes anything.
    /// </summary>
    public void EnsureCanEdit(Guid creatorId)
    {
        if (RoleOf(creatorId) is not (StoryRole.Owner or StoryRole.Editor))
        {
            throw new StoryEditNotPermittedException();
        }
    }

    /// <summary>
    /// Refuses a creator who may not manage the story's members: anyone but
    /// its Owner. A command asks this before it changes anything.
    /// </summary>
    public void EnsureCanManageMembers(Guid creatorId)
    {
        if (RoleOf(creatorId) is not StoryRole.Owner)
        {
            throw new MemberManagementNotPermittedException();
        }
    }

    private static void EnsureDefined(StoryRole role)
    {
        if (!Enum.IsDefined(role))
        {
            throw new ArgumentOutOfRangeException(nameof(role), role, "The story role is not defined.");
        }
    }

    private Chapter FindChapter(Guid chapterId) =>
        _chapters.Find(chapter => chapter.Id == chapterId) ?? throw new ChapterNotFoundException();

    private void RenumberChapters()
    {
        for (var position = 0; position < _chapters.Count; position++)
        {
            _chapters[position].MoveTo(position);
        }
    }

    private StoryMember FindMember(Guid creatorId) =>
        _members.Find(member => member.CreatorId == creatorId) ?? throw new StoryMemberNotFoundException();

    private StoryRole? RoleOf(Guid creatorId) =>
        _members.Find(member => member.CreatorId == creatorId)?.Role;
}
