# QuietPaste

QuietPaste is a lightweight local-first clipboard history helper for Windows.

The goal is simple: keep useful copied text available, searchable, and lightly organized without turning the app into a heavy clipboard manager.

QuietPaste is currently an early MVP. It is usable for basic testing, but still experimental.

## Current status

QuietPaste is an early public MVP focused on:

- clipboard history
- simple search
- predictable tags
- local saved state
- minimal UI
- local-first behavior

It is not intended to be a full productivity suite or a complex clipboard automation tool.

## Features

- Capture copied text
- Ignore empty or whitespace-only clipboard entries
- Avoid obvious duplicate spam
- Move repeated copied text back to the top
- Preserve pinned/manual metadata where possible
- Search copied content
- Search by tags
- Edit tags manually
- Normalize tags into a predictable format
- Local history persistence
- Safer startup handling for saved state
- Basic layout protection for narrow windows

## Download

Go to the latest GitHub Release and download the Windows `.zip` build.

Example:

`QuietPaste-v0.1.0-win-x64.zip`

Then:

1. Extract the `.zip`
2. Run `QuietPaste.App.exe`

This is an unsigned early build, so Windows SmartScreen may show a warning.

If that happens, choose:

`More info → Run anyway`

## Build from source

Requirements:

- Windows
- .NET 8 SDK
- Visual Studio 2022 or compatible Windows/.NET development tools

Clone the repo:

`git clone https://github.com/lkzMini/QuietPaste.git`

Enter the project folder:

`cd QuietPaste`

Build the solution:

`dotnet build .\QuietPaste.sln -c Release`

If the solution name is different, check available solution files with:

`dir *.sln`

## Creating a local zip build

If the included release script is available, run:

`.\scripts\build-release.ps1 -CreateZip`

The script should publish the app under:

`artifacts\publish\win-x64\`

and create a `.zip` artifact under:

`artifacts\`

If the script is not available or fails, you can manually build and zip the Release output folder after confirming the app runs correctly.

## Manual QA checklist

Before publishing a release, test:

1. Open the app
2. Copy normal text
3. Confirm the item appears
4. Copy the same text repeatedly
5. Confirm duplicate behavior is sane
6. Search by copied text
7. Select an item
8. Edit tags
9. Delete an item
10. Restart the app and confirm history loads
11. Resize the window and confirm the UI does not visually break

## Known limitations

- Early MVP
- Windows-focused
- Unsigned executable
- No installer yet
- No automated tests yet
- Packaging is currently a simple `.zip`
- The app may still change quickly between versions
- The zip build may still depend on the correct Windows App SDK/runtime prerequisites on the target machine

## Privacy

QuietPaste is designed as a local-first app.

The current MVP focuses on local clipboard history and local saved state. It does not require an account, cloud sync, or an online service.

## Roadmap ideas

Possible future improvements:

- Better installer or MSIX packaging
- More robust import/export
- Optional clear-history controls
- Better keyboard shortcuts
- Improved pin/favorite workflows
- More predictable filtering/sorting options
- Automated tests
- Better first-run experience

## License

This project is released under the MIT License.
