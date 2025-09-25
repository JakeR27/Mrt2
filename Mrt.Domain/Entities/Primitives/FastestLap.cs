namespace Mrt.Domain.Entities.Primitives
{
    public readonly struct FastestLap
    {
        public Laptime Laptime { get; init; }
        public int LapNumber { get; init; }

        public FastestLap(TimeSpan laptime, int lapNumber)
        {
            if (laptime <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(laptime), "Laptime must be a positive duration.");
            if (lapNumber <= 0) throw new ArgumentOutOfRangeException(nameof(lapNumber), "Lap number must be a positive integer.");
            Laptime = laptime;
            LapNumber = lapNumber;
        }

        public FastestLap(IEnumerable<SessionLap> laps)
        {
            var safeLaps = laps.ToList();
            if (!safeLaps.Any()) throw new ArgumentException("Laps collection cannot be empty.", nameof(laps));

            var min = TimeSpan.MaxValue;
            var minIndex = -1;
            for (int i = 0; i < safeLaps.Count; i++)
            {
                if (safeLaps[i].Laptime < min)
                {
                    min = safeLaps[i].Laptime;
                    minIndex = i;
                }
            }
            if (minIndex == -1) throw new ArgumentException("Laps collection does not contain any valid laptimes.", nameof(laps));
            Laptime = safeLaps[minIndex].Laptime;
            LapNumber = safeLaps[minIndex].LapNumber;
        }

        public override string ToString()
        {
            return $"{Laptime.ToString()} ({LapNumber})";
        }
    }
}
