using TinyUrl.Core.Models;
using TinyUrl.Core.Services;

const string BaseUrl = "tinyurl.com/";

var svc = new UrlShortenerService();

PrintHelp();

while (true)
{
    Console.Write("\n> ");
    var input = Console.ReadLine()?.Trim();
    if (string.IsNullOrEmpty(input)) continue;

    string[] parts = input.Split(' ', 3, StringSplitOptions.RemoveEmptyEntries);
    string cmd = parts[0].ToLowerInvariant();

    try
    {
        switch (cmd)
        {
            case "c" when parts.Length == 2:
                Console.WriteLine(BaseUrl + svc.Shorten(parts[1]));
                break;

            case "c" when parts.Length == 3:
                Console.WriteLine(BaseUrl + svc.Shorten(parts[1], customCode: parts[2]));
                break;

            case "e" when parts.Length == 2:
                Console.WriteLine(svc.Expand(parts[1]));
                break;

            case "d" when parts.Length == 2:
                svc.Delete(parts[1]);
                Console.WriteLine("Deleted.");
                break;

            case "s" when parts.Length == 2:
                PrintStats(svc.GetStats(parts[1]));
                break;

            case "l":
                var all = svc.GetAll();
                if (all.Count == 0) { Console.WriteLine("(empty)"); break; }
                foreach (var entry in all) PrintStats(entry);
                break;

            case "help":
                PrintHelp();
                break;

            case "q":
                return;

            default:
                Console.WriteLine("Unknown command. Type 'help' for usage.");
                break;
        }
    }
    catch (ShortCodeNotFoundException ex)  { Console.WriteLine($"[not found] {ex.Message}"); }
    catch (ShortCodeConflictException ex)  { Console.WriteLine($"[conflict]  {ex.Message}"); }
    catch (InvalidLongUrlException ex)     { Console.WriteLine($"[invalid]   {ex.Message}"); }
    catch (ArgumentException ex)           { Console.WriteLine($"[bad input] {ex.Message}"); }
}

static void PrintStats(UrlStats s) =>
    Console.WriteLine($"  tinyurl.com/{s.ShortCode,-15} {s.ClickCount,6} click(s)  {s.LongUrl}");

static void PrintHelp() =>
    Console.WriteLine("""
        Adroit TinyURL Service
        ──────────────────────────────────────────────────────────
        C <longUrl>             Create short URL (auto-generated code)
        C <longUrl> <custom>    Create short URL with a custom code
        E <code>                Expand short code to its long URL (counts as a click)
        D <code>                Delete short URL
        S <code>                Show click count for a short code
        L                       List all short URLs
        Q                       Quit
        """);
