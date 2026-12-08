using System.Collections.Generic;
using System.Linq;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Bindings;
using osu.Framework.Localisation;
using osu.Game.Beatmaps;
using osu.Game.Beatmaps.Legacy;
using osu.Game.Configuration;
using osu.Game.Localisation;
using osu.Game.Overlays.Settings;
using osu.Game.Rulesets.Configuration;
using osu.Game.Rulesets.Difficulty;
using osu.Game.Rulesets.Mania;
using osu.Game.Rulesets.Mania.Configuration;
using osu.Game.Rulesets.Mania.Difficulty;
using osu.Game.Rulesets.Mania.Mods;
using osu.Game.Rulesets.Mania.Replays;
using osu.Game.Rulesets.Mania.Scoring;
using osu.Game.Rulesets.Mania.UI;
using osu.Game.Rulesets.Mods;
using osu.Game.Rulesets.Replays.Types;
using osu.Game.Rulesets.Scoring;
using osu.Game.Rulesets.UI;
using osu.Game.Scoring;
using osu.Game.Screens.Ranking.Statistics;
using osu.Game.Screens.RankingV2.Extended;
using osu.Game.Skinning;

namespace osu.Game.Rulesets.ManiaStairs
{
    /// <summary>
    /// osu!mania, but every converted standard map is played as "stairs": each object goes in the next lane.
    ///
    /// This is a separate ruleset that reuses mania's gameplay. It does not inherit <see cref="ManiaRuleset"/>,
    /// because mania is a legacy ruleset (online ID 3) and lazer would then treat this one as a duplicate of mania
    /// and never load it. Instead it hands almost everything to a private mania instance.
    /// </summary>
    public class ManiaStairsRuleset : Ruleset
    {
        public const string SHORT_NAME = "maniastairs";

        /// <summary>Key count for converted maps when no key mod is selected.</summary>
        public const int DEFAULT_KEYS = 4;

        private readonly ManiaRuleset mania = new ManiaRuleset();

        public override string Description => "osu!mania stairs";
        public override string ShortName => SHORT_NAME;
        public override string PlayingVerb => "Climbing stairs";
        // Whatever the running lazer's mania says. CURRENT_RULESET_API_VERSION would be fixed when this is compiled, and
        // lazer refuses a ruleset whose value isn't its own, so a lazer that bumps it would refuse this one even if
        // nothing it uses changed. Real incompatibilities still show up: lazer test-loads every ruleset at startup.
        public override string RulesetAPIVersionSupported => mania.RulesetAPIVersionSupported;

        public override Drawable CreateIcon() => new SpriteIcon { Icon = FontAwesome.Solid.Signal };

        // Conversion is the only part that is ours.
        public override IBeatmapConverter CreateBeatmapConverter(IBeatmap beatmap) => new StairsBeatmapConverter(beatmap, this);

        // Gameplay, scoring and difficulty are mania's, but tied to this ruleset so settings, key bindings and scores are its own.
        public override DrawableRuleset CreateDrawableRulesetWith(IBeatmap beatmap, IReadOnlyList<Mod>? mods = null) => new DrawableManiaRuleset(this, beatmap, mods);
        public override ScoreProcessor CreateScoreProcessor() => new ManiaScoreProcessor();
        public override HealthProcessor CreateHealthProcessor(double drainStartTime) => new ManiaHealthProcessor(drainStartTime);
        public override PerformanceCalculator CreatePerformanceCalculator() => new ManiaPerformanceCalculator();
        public override DifficultyCalculator CreateDifficultyCalculator(IWorkingBeatmap beatmap) => new ManiaDifficultyCalculator(RulesetInfo, beatmap);
        public override IConvertibleReplayFrame CreateConvertibleReplayFrame() => new ManiaReplayFrame();
        public override IRulesetConfigManager CreateConfig(SettingsStore? settings) => new ManiaRulesetConfigManager(settings, RulesetInfo);
        public override RulesetSettingsSubsection CreateSettings() => new StairsSettingsSubsection(this);
        public override ISkin? CreateSkinTransformer(ISkin skin, IBeatmap beatmap) => mania.CreateSkinTransformer(skin, beatmap);
        public override ScoreMultiplierCalculator CreateScoreMultiplierCalculator(ScoreMultiplierContext context) => mania.CreateScoreMultiplierCalculator(context);

        public override IEnumerable<Mod> GetModsFor(ModType type)
        {
            var mods = mania.GetModsFor(type);
            return type == ModType.Conversion ? mods.Prepend(new ManiaStairsModOptions()) : mods;
        }

        public override IEnumerable<Mod> ConvertFromLegacyMods(LegacyMods mods) => mania.ConvertFromLegacyMods(mods);
        public override LegacyMods ConvertToLegacyMods(Mod[] mods) => mania.ConvertToLegacyMods(mods.Where(m => m is not ManiaStairsModOptions).ToArray());

        // Key bindings: same layouts as mania (1K-10K, dual stages), stored for this ruleset.
        public override LocalisableString VariantDescription => mania.VariantDescription;
        public override IEnumerable<int> GameplayVariants => mania.GameplayVariants;
        public override IEnumerable<KeyBinding> GetDefaultKeyBindings(int variant = 0) => mania.GetDefaultKeyBindings(variant);
        public override LocalisableString GetVariantName(int variant) => mania.GetVariantName(variant);

        public override IEnumerable<HitResult> GetValidHitResults() => mania.GetValidHitResults();
        public override StatisticItem[] CreateStatisticsForScore(ScoreInfo score, IBeatmap playableBeatmap) => mania.CreateStatisticsForScore(score, playableBeatmap);
        public override ExtendedRankingRulesetContent CreateStatisticsForResults(IScoreInfo score, IBeatmap playableBeatmap) => mania.CreateStatisticsForResults(score, playableBeatmap);

        // Song select: show the stairs key count instead of mania's own convert guess.
        public override int GetVariantForBeatmap(IBeatmapInfo beatmapInfo, IReadOnlyList<Mod>? mods = null)
            => isConvert(beatmapInfo) ? KeyCount(mods) : mania.GetVariantForBeatmap(beatmapInfo, mods);

        public override BeatmapDifficulty GetAdjustedDisplayDifficulty(IBeatmapInfo beatmapInfo, IReadOnlyCollection<Mod> mods)
        {
            var difficulty = mania.GetAdjustedDisplayDifficulty(beatmapInfo, mods);

            if (isConvert(beatmapInfo))
                difficulty.CircleSize = KeyCount(mods);

            return difficulty;
        }

        public override IEnumerable<RulesetBeatmapAttribute> GetBeatmapAttributesForDisplay(IBeatmapInfo beatmapInfo, IReadOnlyCollection<Mod> mods)
        {
            foreach (var attribute in mania.GetBeatmapAttributesForDisplay(beatmapInfo, mods))
            {
                if (attribute.Acronym == "KC" && isConvert(beatmapInfo))
                {
                    yield return new RulesetBeatmapAttribute(SongSelectStrings.KeyCount, @"KC", KeyCount(null), KeyCount(mods), attribute.MaxValue)
                    {
                        Description = attribute.Description,
                    };
                }
                else
                    yield return attribute;
            }
        }

        /// <summary>Total columns for a converted map: 4 unless a key mod says otherwise, doubled by dual stages.</summary>
        public static int KeyCount(IEnumerable<Mod>? mods)
        {
            var list = mods?.ToList() ?? new List<Mod>();
            int keys = list.OfType<ManiaKeyMod>().FirstOrDefault()?.KeyCount ?? DEFAULT_KEYS;
            return list.Any(m => m is ManiaModDualStages) ? keys * 2 : keys;
        }

        private static bool isConvert(IBeatmapInfo beatmapInfo) => beatmapInfo.Ruleset.ShortName != ManiaRuleset.SHORT_NAME;
    }
}
