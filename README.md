# QuietPaste

QuietPaste is a small local-first clipboard history helper for Windows.

It is intentionally narrow in scope: copy text, keep a lightweight history, search it quickly, and organize it with simple rule-based tags.

## Early MVP status

QuietPaste is an **early MVP**. It is useful today, but it is not production-grade software yet.

The current goal is stability, clarity, and predictability in a public repo, not feature breadth.

## Current features

- Monitors clipboard **text** changes
- Saves clipboard history locally on the same PC
- Prevents obvious duplicate spam for repeated copies of the same text
- Search across:
  - copied content
  - tags
  - content type aliases
- Simple filters:
  - All
  - Links
  - Text
  - Code
  - Paths
  - Favorites
- Pin favorite items
- Delete a single item or clear the full history
- Conservative automatic tagging for:
  - links
  - email addresses
  - phone numbers
  - Windows paths
  - code-like snippets
  - long text
- Domain-based tags for common sites such as:
  - YouTube
  - GitHub
  - Discord
  - Reddit
  - X / Twitter
  - MercadoLibre
  - Google Docs
  - Notion
- Minimal local settings:
  - history limit
  - clear history on exit
- Editable tags for the selected history item

## Known limitations

- Text clipboard only
- No tray integration
- No image clipboard support
- No cloud sync
- No OCR
- No export/import
- No startup-with-Windows integration yet
- No formal automated test suite yet
- UI and packaging are still early-MVP quality

## Privacy / local data

QuietPaste is designed to be **local-only**.

- No telemetry
- No login
- No online services
- No cloud sync

Local app data is stored under:

- `%LOCALAPPDATA%\\QuietPaste\\history.json`
- `%LOCALAPPDATA%\\QuietPaste\\settings.json`

## Build and run locally

### Requirements

- Windows 10/11
- Visual Studio 2022 with:
  - .NET desktop development
  - Windows App SDK / WinUI 3 support
- .NET 8 SDK

### Open in Visual Studio

1. Open `QuietPaste.sln`
2. Restore packages if prompted
3. Set `QuietPaste.App` as the startup project
4. Run with **x64**

### CLI

If your local environment is configured for WinUI 3 builds:

```powershell
dotnet restore .\QuietPaste.sln
dotnet build .\src\QuietPaste.App\QuietPaste.App.csproj -c Debug -p:Platform=x64
```

### Release script

A simple release helper is available at:

```powershell
.\scripts\build-release.ps1
```

It publishes to `artifacts\publish\win-x64\` and can optionally create a zip from the publish output.

## Project direction

QuietPaste is meant to stay:

- lightweight
- local-first
- predictable
- easy to maintain

This repo is intentionally avoiding the complexity of a full advanced clipboard manager.
