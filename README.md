# jeroAmmoBox1x1

Server mod for SPT (Single Player Tarkov) that resizes `2x1` ammo boxes to `1x1`.

## Requirements

- SPT 5.0.x (EFT `1.3.5.1`)

## Installation

1. Build the project or download the latest release (`v3.0.0`)
2. Copy `jeroAmmoBox1x1.dll` to `SPT_Runtime/user/mods/jero-jeroAmmoBox1x1/` in your SPT folder
3. Start the SPT server

## Behavior

- Runs on server startup (`OnLoadOrder.PostLoad + 10`) after other item mods have loaded
- Finds all items with Parent ID `543be5cb4bdc2deb348b4568` (Ammo Box) whose size is `2x1` and changes their width to `1` (`1x1`)
- Logs the number of adjusted ammo boxes (`[JERO] <count> ammo boxes adjusted!`)

## Build

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0).

```powershell
dotnet build -c Release
```

Output: `bin/Release/jeroAmmoBox1x1/jeroAmmoBox1x1.dll`.

## License

MIT

## Author

jero
