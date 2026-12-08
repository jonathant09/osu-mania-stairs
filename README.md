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

Any from **2026.916.0** (September 2026) on, release or tachyon: the same DLL works in all of them. Older versions
can't load it: they run on .NET 8, and before 2026.818 lazer's ruleset API was different. Every build is checked
against a range of lazer versions, from 2026.916.0 to the newest, and the check runs again every week to catch new
lazer versions. A future lazer update could still change something the ruleset uses; if it stops showing up in the
toolbar (or lazer shows an error about it) after an update, check for a newer release.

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

This builds the same DLL as a release, against the osu! packages on NuGet, and on Windows copies it into
`%APPDATA%\osu\rulesets`. Close lazer first, since it locks the DLL while running, and restart it afterwards.

```powershell
dotnet build -c Release -p:Install=true
```

On macOS or Linux, pass your `rulesets` folder:

```powershell
dotnet build -c Release -p:Install=true -p:RulesetsDir="$HOME/.local/share/osu/rulesets"
```

Or build without `-p:Install=true` and copy `bin/Release/net10.0/osu.Game.Rulesets.ManiaStairs.dll` yourself.

### How it works in every lazer version

- It's built against the newest osu! packages (`OsuVersion` in the `.csproj`), so on tachyon it can fill in the new
  results screen. Older lazer versions never ask for that, so it doesn't matter that they don't have it; everything
  it does call exists back to 2026.916.
- After compiling, `tools/ClearReferenceVersions.cs` makes the DLL accept any version of lazer's assemblies
  (`AnyLazerVersion.targets` says why). Without that, a ruleset built for a newer lazer doesn't load in an older one.
- It reports the running lazer's ruleset API version as its own, so a lazer update that bumps it doesn't turn the
  ruleset away when nothing it uses changed.

### Checking a lazer version

`tools/CompatCheck` loads the DLL the way lazer does and compiles every method in it against a given lazer version,
so it finds anything that version doesn't have. Against a version on NuGet, or your installed lazer:

```powershell
dotnet run -c Release --project tools/CompatCheck -p:OsuVersion=2026.1124.0 -- bin/Release/net10.0/osu.Game.Rulesets.ManiaStairs.dll
```

```powershell
dotnet run -c Release --project tools/CompatCheck -p:LazerDir="$env:LOCALAPPDATA\osulazer\current" -- bin/Release/net10.0/osu.Game.Rulesets.ManiaStairs.dll
```

GitHub Actions runs it against a range of versions on every push and every week.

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
- `AnyLazerVersion.targets`, `tools/ClearReferenceVersions.cs`: let the DLL load in any lazer version.
- `tools/CompatCheck`: checks the DLL against a lazer version.
- `.github/workflows/release.yml`: builds and checks every push (and weekly), and publishes a release for every `v*`
  tag.
