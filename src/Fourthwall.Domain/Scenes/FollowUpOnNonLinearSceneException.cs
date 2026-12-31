namespace Fourthwall.Domain.Scenes;

public sealed class FollowUpOnNonLinearSceneException : Exception
{
    public FollowUpOnNonLinearSceneException()
        : base("Only a Linear scene has a follow-up.")
    {
    }
}
