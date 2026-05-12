# TinyURL Mock Service

A proof-of-concept TinyURL-style URL shortener built in C# .NET 10. Runs at the command line with an in-memory store — no web service, no database.

## Projects

| Project | Description |
|---|---|
| `TinyUrl.Core` | Service layer — models, interface, and implementation |
| `TinyUrl.Console` | Interactive command-line REPL |
| `TinyUrl.Tests` | xUnit test suite |

## Features

- Create short URLs with an auto-generated or custom code
- Expand a short code to its original long URL (tracks click count)
- Delete a short URL
- View click statistics for a short code
- List all stored mappings
- Thread-safe in-memory store

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Run the tests

```bash
dotnet test
```

## Run the console app

```bash
dotnet run --project TinyUrl.Console
```

## Commands

| Command | Description |
|---|---|
| `C <longUrl>` | Create short URL (auto-generated code) |
| `C <longUrl> <custom>` | Create short URL with a custom code |
| `E <code>` | Expand short code to its long URL (counts as a click) |
| `D <code>` | Delete short URL |
| `S <code>` | Show click count for a short code |
| `L` | List all short URLs |
| `Q` | Quit |
