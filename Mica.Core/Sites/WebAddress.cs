namespace Mica.Core.Sites;

/// <summary>Parses an address typed by the user, defaulting bare hosts to HTTPS.</summary>
public static class WebAddress
{
    public static bool TryParse(string input, out Uri address)
    {
        address = null!;
        input = input.Trim();
        if (input.Length == 0) return false;
        if (!input.Contains("://", StringComparison.Ordinal)) input = "https://" + input;
        return Uri.TryCreate(input, UriKind.Absolute, out address!)
            && address.Scheme is "https" or "http"
            && !string.IsNullOrEmpty(address.Host);
    }
}
