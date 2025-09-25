namespace Mrt.Domain.Entities.Primitives
{
    public struct Laptime
    {
        private TimeSpan _laptime;

        public Laptime(TimeSpan laptime)
        {
            if (laptime <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(laptime), "Laptime must be a positive duration.");
            _laptime = laptime;
        }

        public static implicit operator TimeSpan(Laptime laptime) => laptime._laptime;
        public static implicit operator Laptime(TimeSpan timespan) => new(timespan);

        public override string ToString()
        {
            if (_laptime.Hours > 0)
            {
                return $"{_laptime.TotalHours:F0}:{_laptime.Minutes:D2}:{_laptime.Seconds:D2}.{_laptime.Milliseconds:D3}";
            }
            else if (_laptime.Minutes > 0)
            {
                return $"{_laptime.Minutes}:{_laptime.Seconds:D2}.{_laptime.Milliseconds:D3}";
            }
            else
            {
                return $"{_laptime.Seconds}.{_laptime.Milliseconds:D3}";
            }
        }
    }
}
