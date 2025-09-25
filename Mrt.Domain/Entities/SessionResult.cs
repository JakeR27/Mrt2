namespace Mrt.Domain.Entities;

public class SessionResult
{
    private SessionResult() { }
    
    public Guid Id { get; private set; }
    public Guid SessionId { get; private set; }
    public Session Session { get; private set; }
    
    public int CompetitorNumber { get; private set; }
    public int Position { get; private set; }
    
    public FinishStatus Status { get; private set; }
    
    public enum FinishStatus
    {
        Unknown = 0,
        Finished = 1,
        Dnf = 2,
        Dns = 3,
        Dsq = 4
    }
    
    public static SessionResult Create(Guid sessionId, int competitorNumber, int position, FinishStatus status)
    {
        if (sessionId == Guid.Empty) throw new ArgumentException("Session ID cannot be empty.", nameof(sessionId));
        if (competitorNumber <= 0) throw new ArgumentOutOfRangeException(nameof(competitorNumber), "Competitor number must be a positive integer.");
        if (position <= 0) throw new ArgumentOutOfRangeException(nameof(position), "Position must be a positive integer.");
        if (!Enum.IsDefined(status)) throw new ArgumentOutOfRangeException(nameof(status), "Finish status is not a recognised value.");
        
        return new SessionResult
        {
            Id = Guid.NewGuid(),
            SessionId = sessionId,
            CompetitorNumber = competitorNumber,
            Position = position,
            Status = status
        };
    }
    
    public void UpdatePosition(int position)
    {
        if (position <= 0) throw new ArgumentOutOfRangeException(nameof(position), "Position must be a positive integer.");
        Position = position;
    }
    
    public void UpdateStatus(FinishStatus status)
    {
        if (!Enum.IsDefined(status)) throw new ArgumentOutOfRangeException(nameof(status), "Finish status is not a recognised value.");
        Status = status;
    }
}