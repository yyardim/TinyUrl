namespace TinyUrl.Core.Models;

public sealed class ShortCodeNotFoundException(string shortCode)
    : Exception($"Short code '{shortCode}' was not found.");

public sealed class ShortCodeConflictException(string shortCode)
    : Exception($"Short code '{shortCode}' is already in use.");

public sealed class InvalidLongUrlException(string url)
    : Exception($"'{url}' is not a valid absolute HTTP/HTTPS URL.");
