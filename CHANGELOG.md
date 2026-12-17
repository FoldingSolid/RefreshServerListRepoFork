# v1.0.101 — RepoServerRefreshFork

- Fixed the `SteamManager.instance` error when clicking **Refresh Servers** in R.E.P.O. v0.5.4. The button now uses the game's own server-list request and authentication flow.
- The button ignores extra clicks while the initial list loads or a search or refresh is in progress.
- Preserved the current search filter after refreshing and returned to the first page of results.
- Added a 30-second timeout. If a refresh times out, the browser redraws the cached list so you can try again.
- Removed the blanket cancellation of server-browser coroutines and unnecessary Harmony initialization.
- Updated the project to .NET Standard 2.1, fixed the solution path, and made the game and BepInEx reference paths configurable.

The fork retains the original plugin GUID, `Textured.ServerRefreshMod`. Install only one version at a time.

# Original releases

## Original icon update

- Updated the icon to show the refresh button.

## v1.0.0

- Initial release.
