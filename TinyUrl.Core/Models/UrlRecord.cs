namespace TinyUrl.Core.Models;

public sealed class UrlRecord
{
    private int _clickCount;

    public string ShortCode { get; }
    public string LongUrl { get; }
    public DateTime CreatedAt { get; }
    public int ClickCount => _clickCount;

    public UrlRecord(string shortCode, string longUrl)
    {
        ShortCode = shortCode;
        LongUrl = longUrl;
        CreatedAt = DateTime.UtcNow;
    }

    internal int IncrementClicks() => Interlocked.Increment(ref _clickCount);
}
