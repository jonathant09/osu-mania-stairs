using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using osu.Game.Audio;
using osu.Game.Beatmaps;
using osu.Game.Rulesets.Mania;
using osu.Game.Rulesets.Mania.Beatmaps;
using osu.Game.Rulesets.Mania.Objects;
using osu.Game.Rulesets.Objects;
using osu.Game.Rulesets.Objects.Types;

namespace osu.Game.Rulesets.ManiaStairs
{
    public enum StairsDirection
    {
        LeftToRight,
        RightToLeft,
        Bounce,
    }

    /// <summary>
    /// Turns every standard object into exactly one mania note, placed in the next lane:
    /// object 0 in lane 1, object 1 in lane 2, ... wrapping around.
    /// Circles become notes (or short holds), sliders and spinners become holds.
    /// Subclasses <see cref="ManiaBeatmapConverter"/> so mania's key-count mods (4K-10K, dual stages) still work.
    /// </summary>
    public class StairsBeatmapConverter : ManiaBeatmapConverter
    {
        public StairsDirection Direction = StairsDirection.LeftToRight;

        /// <summary>1-based lane the first object goes in.</summary>
        public int StartLane = 1;

        /// <summary>When above 0, circles become holds this many beats long.</summary>
        public double CircleHoldBeats;

        private readonly bool sourceIsMania;
        private int index;

        public StairsBeatmapConverter(IBeatmap beatmap, Ruleset ruleset)
            : base(beatmap, ruleset)
        {
            sourceIsMania = beatmap.BeatmapInfo.Ruleset.ShortName == ManiaRuleset.SHORT_NAME;

            if (!sourceIsMania)
                TargetColumns = ManiaStairsRuleset.DEFAULT_KEYS;
        }

        protected override IEnumerable<ManiaHitObject> ConvertHitObject(HitObject original, IBeatmap beatmap, CancellationToken cancellationToken)
        {
            if (original is ManiaHitObject maniaObject)
            {
                yield return maniaObject;
                yield break;
            }

            int columns = TotalColumns;
            double startTime = original.StartTime;
            double endTime = (original as IHasDuration)?.EndTime ?? startTime;

            int column;

            if (sourceIsMania)
            {
                // A real mania map: keep its own columns.
                float x = (original as IHasXPosition)?.X ?? 0;
                column = Math.Clamp((int)Math.Floor(x * columns / 512f), 0, columns - 1);
            }
            else
            {
                column = LaneFor(index++, columns);

                if (endTime <= startTime && CircleHoldBeats > 0)
                    endTime = startTime + beatmap.ControlPointInfo.TimingPointAt(startTime).BeatLength * CircleHoldBeats;
            }

            if (endTime > startTime)
            {
                yield return new HoldNote
                {
                    StartTime = startTime,
                    Duration = endTime - startTime,
                    Column = column,
                    Samples = original.Samples,
                    PlaySlidingSamples = original is IHasPath,
                    NodeSamples = (original as IHasRepeats)?.NodeSamples ?? defaultNodeSamples(original),
                };
            }
            else
            {
                yield return new Note
                {
                    StartTime = startTime,
                    Column = column,
                    Samples = original.Samples,
                };
            }
        }

        private static IList<IList<HitSampleInfo>> defaultNodeSamples(HitObject original) =>
        [
            original.Samples.Where(s => s.Name == HitSampleInfo.HIT_NORMAL).ToList(),
            original.Samples,
        ];

        public int LaneFor(int objectIndex, int columns)
        {
            int start = Math.Clamp(StartLane, 1, columns) - 1;

            switch (Direction)
            {
                case StairsDirection.RightToLeft:
                    return mod(start - objectIndex, columns);

                case StairsDirection.Bounce:
                {
                    if (columns == 1)
                        return 0;

                    // 0 1 2 3 2 1 0 1 2 ... (starting from the chosen lane, heading right)
                    int period = 2 * (columns - 1);
                    int p = mod(start + objectIndex, period);
                    return p < columns ? p : period - p;
                }

                default:
                    return mod(start + objectIndex, columns);
            }
        }

        private static int mod(int a, int n) => ((a % n) + n) % n;
    }
}
