using Mrt.Domain.Entities.Primitives;

namespace Mrt.Domain.Entities.Views
{
    public record SessionResultsLine
    {
        public SessionResult.FinishStatus Status { get; init; }
        public int Position { get; init; }
        public int CompetitorNumber { get; init; }
        public IReadOnlyCollection<Driver> Drivers { get; init; } = [];
        public Team? Team { get; init; }

        public int? PositionChangeAmount { get; init; }
        public int? GridPosition { get; init; }

        public FastestLap? FastestLap { get; init; }

        public Laptime? AverageLap { get; init; }
        public int? LapCount { get; init; }
        public Laptime? TotalTime { get; init; }
    }
}
