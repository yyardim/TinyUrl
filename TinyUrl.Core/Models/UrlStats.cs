namespace TinyUrl.Core.Models;

public sealed record UrlStats(
    string ShortCode, 
    string LongUrl, 
    int ClickCount, 
    DateTime CreatedAt
);
