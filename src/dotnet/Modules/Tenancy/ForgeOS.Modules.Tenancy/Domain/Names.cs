namespace ForgeOS.Modules.Tenancy.Domain;

internal static class Names
{
    public const int MaxLength = 100;

    public static string Normalize(string name, string paramName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name, paramName);

        var trimmed = name.Trim();
        if (trimmed.Length > MaxLength)
        {
            throw new ArgumentException($"Name must be {MaxLength} characters or fewer.", paramName);
        }

        return trimmed;
    }
}