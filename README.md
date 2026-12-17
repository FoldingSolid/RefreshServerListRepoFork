> # RepoServerRefreshFork · 1.0.101
>
> Refreshes the public server browser through R.E.P.O.'s own server-list request. Install BepInEx 5 and [MenuLib](https://thunderstore.io/c/repo/p/REPOModding/MenuLib/), then place `repoServerRefresh.dll` in your profile's `BepInEx/plugins` directory. This fork retains `Textured.ServerRefreshMod`, so install only one version.
>
> Wait for the initial list to load, then select **Refresh Servers**. Extra clicks are ignored during a refresh or search. The browser returns to the first page and reapplies your search. If a refresh times out after 30 seconds, the mod asks the browser to redraw the cached list.
>
> ### Building
>
> Run `dotnet build repoServerRefresh.sln -c Release` with a .NET SDK. The DLL is written to `repoServerRefresh/bin/Release/`. The project uses the default Windows >Steam location and Gale's Default profile. Override `RepoManagedDir` and `BepInExDir` with MSBuild properties if your paths differ.

# RepoServerRefresh

- Refreshes all servers in the repo public game server list, QOL Mod.

## Installation

1. **Ensure you have BepInEx installed**
   - Download BepInEx from [BepInEx Releases](https://github.com/BepInEx/BepInEx/releases)
   - Extract it into your R.E.P.O. game directory

2. **Download MenuLib**
   - Download the latest release from [Thunderstore](https://thunderstore.io/c/repo/p/nickklmao/MenuLib/)
   - Place the `MenuLib.dll` inside `BepInEx/plugins/`
