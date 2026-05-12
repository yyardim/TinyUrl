using System.Collections.Concurrent;
using TinyUrl.Core.Models;
using TinyUrl.Core.Utilities;

namespace TinyUrl.Core.Services;

public sealed class UrlShortenerService : IUrlShortenerService
{
    private const int MaxGenerationAttempts = 10;
    private readonly ConcurrentDictionary<string, UrlRecord> _store = new(StringComparer.Ordinal);

    public string Shorten(string longUrl, string? customCode = null)
    {
        ValidateLongUrl(longUrl);

        if (customCode is not null)
        {
            if (!ShortCodeGenerator.IsValidCode(customCode))
                throw new ArgumentException(
                    "Custom code may only contain letters, digits, hyphens, and underscores (1-15 chars).",
                    nameof(customCode));

            var record = new UrlRecord(customCode, longUrl);
            if (!_store.TryAdd(customCode, record))
                throw new ShortCodeConflictException(customCode);

            return customCode;
        }

        for (int attempt = 0; attempt < MaxGenerationAttempts; attempt++)
        {
            string code = ShortCodeGenerator.Generate(ShortCodeGenerator.DefaultCodeLength);
            UrlRecord record = new(code, longUrl);
            if (_store.TryAdd(code, record))
                return code;
        }

        throw new InvalidOperationException("Failed to generate a unique short code after multiple attempts.");
    }

    public string Expand(string shortCode)
    {
        UrlRecord record = GetRecord(shortCode);
        record.IncrementClicks();

        return record.LongUrl;
    }

    public void Delete(string shortCode)
    {
        if (!_store.TryRemove(shortCode, out _))
            throw new ShortCodeNotFoundException(shortCode);
    }

    public UrlStats GetStats(string shortCode)
    {
        UrlRecord record = GetRecord(shortCode);
        
        return new UrlStats(
            record.ShortCode, 
            record.LongUrl, 
            record.ClickCount, 
            record.CreatedAt
        );
    }

    public IReadOnlyList<UrlStats> GetAll() =>
        _store.Values
              .Select(r => new UrlStats(r.ShortCode, r.LongUrl, r.ClickCount, r.CreatedAt))
              .ToList();

    private UrlRecord GetRecord(string shortCode)
    {
        if (_store.TryGetValue(shortCode, out UrlRecord? record))
            return record!;
        
        throw new ShortCodeNotFoundException(shortCode);
    }

    private static void ValidateLongUrl(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            throw new InvalidLongUrlException(url);
    }
}
