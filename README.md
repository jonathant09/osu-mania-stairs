# osu!mania stairs — custom osu!lazer ruleset

Play any osu!standard map as an osu!mania "stairs" map, with no files to create: each object goes in the
next lane (1 → 2 → 3 → 4 → 1 …). Circles become notes, sliders and spinners become holds of the same length.
This is the idea behind [120-cell/osu-standard-to-mania-converter](https://github.com/120-cell/osu-standard-to-mania-converter),
done live inside lazer instead of writing a new `.osu` file per map.

- [Install (no building needed)](#install-no-building-needed)
- [How to play it](#how-to-play-it)
- [Building from source](#building-from-source)

## Install (no building needed)

A ruleset is a single DLL file that lazer loads from its `rulesets` folder when it starts. There's nothing to run.

1. Download `osu.Game.Rulesets.ManiaStairs.dll` from the
   [latest release](https://github.com/jonathant09/osu-mania-stairs/releases/latest).
2. Close osu!lazer.
3. Put the DLL in the `rulesets` folder inside lazer's data folder (create `rulesets` if it isn't there):
   - **Windows:** `%APPDATA%\osu\rulesets` (paste that into File Explorer's address bar)
   - **macOS:** `~/Library/Application Support/osu/rulesets`
   - **Linux:** `~/.local/share/osu/rulesets`

   If you moved lazer's data somewhere else, lazer can open it for you: in **Settings**, search for "folder" and
   click **Open osu! folder**.
4. Start lazer again.

**Or, on Windows, in one go:** with lazer closed, paste this into PowerShell. It does steps 1 and 3 for the
default data folder:

```powershell
New-Item -ItemType Directory -Force "$env:APPDATA\osu\rulesets" | Out-Null; Invoke-WebRequest "https://github.com/jonathant09/osu-mania-stairs/releases/latest/download/osu.Game.Rulesets.ManiaStairs.dll" -OutFile "$env:APPDATA\osu\rulesets\osu.Game.Rulesets.ManiaStairs.dll"
```

**To update,** do the same with the newer release; it replaces the old file. **To uninstall,** delete the DLL from
the `rulesets` folder.

### Is the download safe?

Every release is built by [GitHub Actions](.github/workflows/release.yml) straight from the source in this
repository, not on anyone's computer, and the build log is linked from the release. Each release also lists the DLL's
SHA-256, and carries a signed build attestation. With the [GitHub CLI](https://cli.github.com/) you can check the
file you downloaded came from that build:

```powershell
gh attestation verify osu.Game.Rulesets.ManiaStairs.dll --repo jonathant09/osu-mania-stairs
```

### Which lazer version?

Each release says which osu!lazer version it was built against. Rulesets are tied to lazer's code, so a big lazer
update can stop it loading (it just won't show up in the toolbar, or lazer shows an error about it). If that happens,
check for a newer release, or [build it yourself](#building-from-source) against your lazer.

## How to play it

1. Pick the new ruleset (signal-bars icon) in the toolbar.
2. In song select, turn on **Show converted beatmaps**, then play any standard map.
3. First time only: set your keys in **Settings → Input → Key bindings → osu!mania stairs → 4K**. It keeps its own
   bindings and scroll settings, separate from mania.

Mods: all mania mods work. Key mods (1K–10K) change the lane count; the default is 4K.
**Stairs Options (ST)** under Conversion changes the direction (left to right, right to left, or bounce
1-2-3-4-3-2-1), the starting lane, and can turn circles into short holds.
To ignore the map's slider velocity changes, use mania's **Constant Speed** mod.

Scores are local only, like any custom ruleset.

## Building from source

Needs the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/jonathant09/osu-mania-stairs.git
cd osu-mania-stairs
```

**Windows, with osu!lazer installed:** this builds against the DLLs of your installed lazer
(`%LOCALAPPDATA%\osulazer\current`), so it always matches your version, and copies the result into
`%APPDATA%\osu\rulesets`. Close lazer first, since it locks the DLL while running, and restart it afterwards.

```powershell
dotnet build -c Release -p:Install=true
```

**After a lazer update**, if the ruleset disappears or lazer shows an error about it, run that command again (and
restart lazer). If the build itself fails, lazer changed something in mania that the code uses.

**Anywhere else** (macOS, Linux, or without lazer installed): it builds against the osu! packages on NuGet instead,
for the lazer version set as `OsuVersion` in the `.csproj`. Pass your `rulesets` folder to install it there:

```powershell
dotnet build -c Release -p:Install=true -p:RulesetsDir="$HOME/.local/share/osu/rulesets"
```

Or build without `-p:Install=true` and copy `bin/Release/net10.0/osu.Game.Rulesets.ManiaStairs.dll` yourself. Add
`-p:UseNuGet=true` to use NuGet even with lazer installed, and `-p:OsuVersion=...` for another lazer version.

### Making a release

Push a version tag; GitHub Actions builds the DLL from NuGet and publishes the release with its checksum and
attestation:

```powershell
git tag v1.0.1
git push origin v1.0.1
```

## Files

- `ManiaStairsRuleset.cs`: a separate ruleset that reuses mania's gameplay, scoring, difficulty and skins.
  It can't simply inherit mania's ruleset: lazer would see mania's online ID and skip it as a duplicate.
- `StairsBeatmapConverter.cs`: the only new logic. One mania note per standard object, lane = object index mod key count.
- `ManiaStairsModOptions.cs`: the Stairs Options mod.
- `StairsSettingsSubsection.cs`: scroll direction / speed / colouring settings for this ruleset.
- `.github/workflows/release.yml`: builds every push, and publishes a release for every `v*` tag.
