using System.Reflection;
using Mrt.Domain.Entities.Views;

namespace Mrt.Domain.Entities;

public class Session
{
    private Session() { }

    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public DateTimeOffset Start { get; private set; }
    public DateTimeOffset End { get; private set; }
    public Guid LayoutId { get; private set; }
    public TrackLayout Layout { get; private set; }
    public SessionType Type { get; private set; }

    public ICollection<SessionResult> Results { get; private set; } = [];
    public ICollection<SessionLap> Laps { get; private set; } = [];
    public ICollection<SessionCompetitor> Competitors { get; private set; } = [];
    public ICollection<SessionGrid> Grids { get; private set; } = [];

    public static Session Create(string name, DateTimeOffset start, DateTimeOffset end, TrackLayout layout, SessionType type)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Session name cannot be null or empty.", nameof(name));
        if (!Enum.IsDefined(type)) throw new ArgumentOutOfRangeException(nameof(type), "Session type is not a recognised value.");

        return new Session
        {
            Name = name,
            Start = start,
            End = end,
            Layout = layout,
            Type = type
        };
    }

    public void AdjustTimings(DateTimeOffset? newStart = null, DateTimeOffset? newEnd = null)
    {
        if (newStart != null) Start = (DateTimeOffset)newStart;
        if (newEnd != null) End = (DateTimeOffset)newEnd;
    }

    public void ChangeType(SessionType type)
    {
        if (!Enum.IsDefined(type)) throw new ArgumentOutOfRangeException(nameof(type), "Session type is not a recognised value.");

        Type = type;
    }

    public void AddResult(int competitorNumber, int position, SessionResult.FinishStatus status)
    {
        var result = SessionResult.Create(Id, competitorNumber, position, status);
        Results.Add(result);
    }

    public void AddLaptime(int competitorNumber, TimeSpan laptime, int lapNumber)
    {
        if (Laps.Any(lap => lap.CompetitorNumber == competitorNumber && lap.LapNumber == lapNumber)) throw new InvalidOperationException("Laptime for this competitor and lap number already exists.");

        var lap = SessionLap.Create(Id, competitorNumber, laptime, lapNumber);
        Laps.Add(lap);
    }

    public void AddCompetitor(int competitorNumber, Guid driverId, Guid? teamId = null)
    {
        // we allow multiple entries for the same competitor number, as drivers can share cars

        var competitor = SessionCompetitor.Create(Id, competitorNumber, teamId);
        Competitors.Add(competitor);
    }

    public void AddGrid(int competitorNumber, int gridPosition)
    {
        if (Grids.Any(g => g.CompetitorNumber == competitorNumber)) throw new InvalidOperationException("Grid position for this competitor already exists.");

        var grid = SessionGrid.Create(Id, competitorNumber, gridPosition);
        Grids.Add(grid);
    }

    public void UpdateCompetitorResult(int competitorNumber, int? newPosition = null, SessionResult.FinishStatus? newStatus = null)
    {
        var result = Results.FirstOrDefault(r => r.CompetitorNumber == competitorNumber);
        if (result == null) throw new InvalidOperationException("No result found for the specified competitor number.");

        if (newPosition != null) result.UpdatePosition((int)newPosition);
        if (newStatus != null) result.UpdateStatus((SessionResult.FinishStatus)newStatus);
    }

    public void UpdateCompetitorLaptime(int competitorNumber, int lapNumber, TimeSpan newLaptime)
    {
        var lap = Laps.FirstOrDefault(l => l.CompetitorNumber == competitorNumber && l.LapNumber == lapNumber);
        if (lap == null) throw new InvalidOperationException("No laptime found for the specified competitor number and lap number.");

        lap.UpdateLaptime(newLaptime);
    }

    public void UpdateCompetitorTeam(int competitorNumber, Guid? newTeamId = null)
    {
        var competitor = Competitors.FirstOrDefault(c => c.CompetitorNumber == competitorNumber);
        if (competitor == null) throw new InvalidOperationException("No competitor found for the specified competitor number.");

        if (newTeamId != null) competitor.UpdateTeam(newTeamId);
    }

    public void UpdateGridPosition(int competitorNumber, int newGridPosition)
    {
        var grid = Grids.FirstOrDefault(g => g.CompetitorNumber == competitorNumber);
        if (grid == null) throw new InvalidOperationException("No grid position found for the specified competitor number.");

        grid.UpdateGridPosition(newGridPosition);
    }

    public enum SessionType
    {
        Unknown = 0,
        Practice = 1,
        Qualifying = 2,
        Race = 3,
    }

}