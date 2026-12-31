using System.Text.RegularExpressions;

namespace Fourthwall.Domain.Scenes;

/// <summary>
/// The name of a stored image file: the 64 lowercase hexadecimal digits of
/// its content's SHA-256 hash, a dot, and an extension of lowercase letters
/// and digits. Which extensions the image store accepts is not decided here.
/// </summary>
public sealed partial record ImageReference
{
    public ImageReference(string value)
    {
        ArgumentNullException.ThrowIfNull(value);

        if (!HashNamedFile().IsMatch(value))
        {
            throw new MalformedImageReferenceException();
        }

        Value = value;
    }

    public string Value { get; }

    // \z and not $: $ also matches before a final line break.
    [GeneratedRegex(@"\A[0-9a-f]{64}\.[a-z0-9]+\z", RegexOptions.CultureInvariant)]
    private static partial Regex HashNamedFile();
}
