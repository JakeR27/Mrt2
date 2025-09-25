namespace Mrt.Domain.Entities;

public class SessionLap
{
    private SessionLap() {}
    
    public Guid Id { get; private set; }
    public Guid SessionId { get; private set; }
    public Session Session { get; private set; }
    
    public int CompetitorNumber { get; private set; }
    public TimeSpan Laptime { get; private set; }
    public int LapNumber { get; private set; }
    
    public Guid? DriverId { get; private set; }
    
    public static SessionLap Create(Guid sessionId, int competitorNumber, TimeSpan laptime, int lapNumber, Guid? driverId = null)
    {
        if (sessionId == Guid.Empty) throw new ArgumentException("Session ID cannot be empty.", nameof(sessionId));
        if (competitorNumber <= 0) throw new ArgumentOutOfRangeException(nameof(competitorNumber), "Competitor number must be a positive integer.");
        if (laptime <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(laptime), "Laptime must be a positive duration.");
        if (lapNumber <= 0) throw new ArgumentOutOfRangeException(nameof(lapNumber), "Lap number must be a positive integer.");
        
        return new SessionLap
        {
            Id = Guid.NewGuid(),
            SessionId = sessionId,
            CompetitorNumber = competitorNumber,
            Laptime = laptime,
            LapNumber = lapNumber,
            DriverId = driverId
        };
    }
    
    public void UpdateLaptime(TimeSpan newLaptime)
    {
        if (newLaptime <= TimeSpan.Zero) throw new ArgumentOutOfRangeException(nameof(newLaptime), "Laptime must be a positive duration.");
        Laptime = newLaptime;
    }
    
    public void UpdateLapNumber(int newLapNumber)
    {
        if (newLapNumber <= 0) throw new ArgumentOutOfRangeException(nameof(newLapNumber), "Lap number must be a positive integer.");
        LapNumber = newLapNumber;
    }
    
    public void UpdateDriver(Guid? newDriverId)
    {
        DriverId = newDriverId;
    }
    
}