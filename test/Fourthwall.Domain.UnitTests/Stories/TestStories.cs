using Fourthwall.Domain.Stories;

namespace Fourthwall.Domain.UnitTests.Stories;

/// <summary>
/// Builds a story through the constructor production code calls.
/// </summary>
internal static class TestStories
{
    public static Story New() => OwnedBy(Guid.NewGuid());

    public static Story OwnedBy(Guid creatorId) =>
        new(Guid.NewGuid(), new StoryTitle("The salt road"), creatorId);
}
