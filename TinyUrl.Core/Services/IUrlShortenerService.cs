using TinyUrl.Core.Models;

namespace TinyUrl.Core.Services;

public interface IUrlShortenerService
{
    /// <summary>Creates a short URL mapping. Omit <paramref name="customCode"/> to auto-generate a code.</summary>
    /// <exception cref="InvalidLongUrlException"/>
    /// <exception cref="ShortCodeConflictException"/>
    string Shorten(string longUrl, string? customCode = null);

    /// <summary>Resolves a short code to its long URL and records a click.</summary>
    /// <exception cref="ShortCodeNotFoundException"/>
    string Expand(string shortCode);

    /// <summary>Removes the mapping for <paramref name="shortCode"/>.</summary>
    /// <exception cref="ShortCodeNotFoundException"/>
    void Delete(string shortCode);

    /// <summary>Returns click statistics for <paramref name="shortCode"/>.</summary>
    /// <exception cref="ShortCodeNotFoundException"/>
    UrlStats GetStats(string shortCode);

    /// <summary>Returns a snapshot of all stored mappings.</summary>
    IReadOnlyList<UrlStats> GetAll();
}
