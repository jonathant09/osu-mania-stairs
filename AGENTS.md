# osu-mania-stairs

A custom osu!lazer ruleset: osu!mania where converted osu!standard maps are played as "stairs" (each object in the
next lane). `StairsBeatmapConverter` is the only new logic; everything else is delegated to a private `ManiaRuleset`.
See README.md for how to play, build, install and release.

- Build and install locally (lazer closed): `dotnet build -c Release -p:Install=true`. It always builds against the
  osu! packages on NuGet, so a local build is the same DLL as a release.
- Releases: push a `v*` tag; `.github/workflows/release.yml` builds, checks and publishes the DLL with an attestation.
- One DLL works in every lazer from `MinLazerVersion` (2026.916.0: .NET 10, and the 2026.818 ruleset API) to the
  newest, release and tachyon. Keep it that way:
  - `OsuVersion` is the newest osu! packages, for tachyon-only overrides like `CreateStatisticsForResults`. Overriding
    something an older lazer lacks is fine (it's never called there); calling something it lacks is not.
  - Keep `AnyLazerVersion.targets`: it sets the DLL's osu! reference versions to 0.0.0.0. Without it, lazer's
    resolver hands an older lazer's `osu.Game` to a ruleset built for a newer one, and nothing loads.
  - `RulesetAPIVersionSupported` returns mania's, so a lazer that bumps the API version doesn't refuse the ruleset.
  - Check changes with `tools/CompatCheck` (README, "Checking a lazer version"); CI runs it over a range of versions on
    every push and weekly. Its `latest` job failing means a new lazer broke something.
- Don't change `ShortName` (`maniastairs`) or the namespace/assembly name: lazer stores scores, settings and key
  bindings against them, and changing them needs a migration of lazer's `client.realm`.
- Don't inherit `ManiaRuleset`: lazer would treat the ruleset as a duplicate of mania (online ID 3) and not load it.
- Only append to the `StairsDirection` enum: saved mod settings may store its values as numbers.

## Attribution

When the commit author, PR author or acting GitHub account is jonathant09 or an agent which acts for jonathant09:

- Don't add a "Co-Authored-By:" trailer naming any AI agent.
- Don't add "Generated with …" or similar agent attribution to commits, PRs or comments.

For anyone else, follow their own settings and leave attribution as it is.
