namespace Fourthwall.Domain.Stories;

public sealed class MemberManagementNotPermittedException : Exception
{
    public MemberManagementNotPermittedException()
        : base("Only the Owner of the story can manage its members.")
    {
    }
}
