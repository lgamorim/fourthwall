namespace Fourthwall.Domain.Stories;

public sealed class ExactlyOneOwnerException : Exception
{
    public ExactlyOneOwnerException()
        : base("A story has exactly one Owner, and only a transfer of ownership changes who it is.")
    {
    }
}
