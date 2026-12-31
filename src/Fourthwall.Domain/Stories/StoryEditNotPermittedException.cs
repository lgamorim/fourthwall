namespace Fourthwall.Domain.Stories;

public sealed class StoryEditNotPermittedException : Exception
{
    public StoryEditNotPermittedException()
        : base("Only the Owner or an Editor of the story can change it.")
    {
    }
}
