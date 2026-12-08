using osu.Framework.Bindables;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Beatmaps;
using osu.Game.Configuration;
using osu.Game.Rulesets.Mods;

namespace osu.Game.Rulesets.ManiaStairs
{
    /// <summary>
    /// Optional settings for the stairs pattern. Without this mod: left to right, starting in lane 1, circles are taps.
    /// </summary>
    public class ManiaStairsModOptions : Mod, IApplicableToBeatmapConverter
    {
        public override string Name => "Stairs Options";
        public override string Acronym => "ST";
        public override LocalisableString Description => "Change the stairs direction, starting lane, or turn circles into holds.";
        public override ModType Type => ModType.Conversion;
        public override IconUsage? Icon => FontAwesome.Solid.Signal;
        public override bool Ranked => false;

        [SettingSource("Direction", "Which way the notes walk across the lanes.")]
        public Bindable<StairsDirection> Direction { get; } = new Bindable<StairsDirection>(StairsDirection.LeftToRight);

        [SettingSource("Starting lane", "The lane the first note goes in.")]
        public BindableInt StartLane { get; } = new BindableInt(1)
        {
            MinValue = 1,
            MaxValue = 10,
        };

        [SettingSource("Circles as holds (beats)", "0 keeps circles as taps. Above 0, circles become holds this many beats long.")]
        public BindableDouble CircleHoldBeats { get; } = new BindableDouble
        {
            MinValue = 0,
            MaxValue = 2,
            Precision = 0.25,
        };

        public void ApplyToBeatmapConverter(IBeatmapConverter beatmapConverter)
        {
            if (beatmapConverter is not StairsBeatmapConverter stairs)
                return;

            stairs.Direction = Direction.Value;
            stairs.StartLane = StartLane.Value;
            stairs.CircleHoldBeats = CircleHoldBeats.Value;
        }
    }
}
