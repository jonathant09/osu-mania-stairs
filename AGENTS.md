# osu-mania-stairs

A custom osu!lazer ruleset: osu!mania where converted osu!standard maps are played as "stairs" (each object in the
next lane). `StairsBeatmapConverter` is the only new logic; everything else is delegated to a private `ManiaRuleset`.
See README.md for how to play, build, install and release.

- Build and install locally (lazer closed): `dotnet build -c Release -p:Install=true`. CI and machines without lazer
  build against NuGet (`-p:UseNuGet=true`, version in `OsuVersion` in the .csproj).
- Releases: push a `v*` tag; `.github/workflows/release.yml` builds and publishes the DLL with an attestation.
- Don't change `ShortName` (`maniastairs`) or the namespace/assembly name: lazer stores scores, settings and key
  bindings against them, and changing them needs a migration of lazer's `client.realm`.
- Don't inherit `ManiaRuleset`: lazer would treat the ruleset as a duplicate of mania (online ID 3) and not load it.
- Only append to the `StairsDirection` enum: saved mod settings may store its values as numbers.

## Attribution

When the commit author, PR author or acting GitHub account is jonathant09 or an agent which acts for jonathant09:

- Don't add a "Co-Authored-By:" trailer naming any AI agent.
- Don't add "Generated with …" or similar agent attribution to commits, PRs or comments.

For anyone else, follow their own settings and leave attribution as it is.
