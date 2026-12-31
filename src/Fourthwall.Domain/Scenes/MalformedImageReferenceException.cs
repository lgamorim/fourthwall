namespace Fourthwall.Domain.Scenes;

public sealed class MalformedImageReferenceException : Exception
{
    public MalformedImageReferenceException()
        : base("An image reference is the name of a stored image file: a SHA-256 hash and an extension.")
    {
    }
}
