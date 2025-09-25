namespace Mrt.Domain.Entities;

public class SessionCompetitor
{
    private SessionCompetitor() {}
    
    public Guid Id { get; private set; }
    public Session Session { get; private set; }
    public Guid SessionId { get; private set; }
    
    public int CompetitorNumber { get; private set; }
    public Team? Team { get; private set; }
    public Guid? TeamId { get; private set; }
    
    public ICollection<SessionCompetitorMember> Members { get; private set; } = [];
    
    public static SessionCompetitor Create(Guid sessionId, int competitorNumber, Guid? teamId = null)
    {
        if (sessionId == Guid.Empty) throw new ArgumentException("Session ID cannot be empty.", nameof(sessionId));
        if (competitorNumber <= 0) throw new ArgumentOutOfRangeException(nameof(competitorNumber), "Competitor number must be a positive integer.");
        
        return new SessionCompetitor
        {
            Id = Guid.NewGuid(),
            SessionId = sessionId,
            CompetitorNumber = competitorNumber,
            TeamId = teamId
        };
    }

    public void AddDriver(Guid driverId)
    {
        if (driverId == Guid.Empty) throw new ArgumentException("Driver ID cannot be empty.", nameof(driverId));
        if (Members.Any(m => m.DriverId == driverId)) throw new InvalidOperationException("This driver is already added to the competitor.");
        
        var member = SessionCompetitorMember.Create(Id, driverId);
        Members.Add(member);
    }
    
    public void UpdateTeam(Guid? newTeamId)
    {
        TeamId = newTeamId;
    }
}