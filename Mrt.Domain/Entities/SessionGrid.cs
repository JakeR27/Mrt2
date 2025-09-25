namespace Mrt.Domain.Entities;

public class SessionGrid
{
    private SessionGrid() {}
    
    public Guid Id { get; private set; }
    
    public Session Session { get; private set; }
    public Guid SessionId { get; private set; }
    
    public int CompetitorNumber { get; private set; }
    public int GridPosition { get; private set; }
    
    public static SessionGrid Create(Guid sessionId, int competitorNumber, int gridPosition)
    {
        if (sessionId == Guid.Empty) throw new ArgumentException("Session ID cannot be empty.", nameof(sessionId));
        if (competitorNumber <= 0) throw new ArgumentOutOfRangeException(nameof(competitorNumber), "Competitor number must be a positive integer.");
        if (gridPosition <= 0) throw new ArgumentOutOfRangeException(nameof(gridPosition), "Grid position must be a positive integer.");
        
        return new SessionGrid
        {
            Id = Guid.NewGuid(),
            SessionId = sessionId,
            CompetitorNumber = competitorNumber,
            GridPosition = gridPosition
        };
    }
    
    public void UpdateGridPosition(int newGridPosition)
    {
        if (newGridPosition <= 0) throw new ArgumentOutOfRangeException(nameof(newGridPosition), "Grid position must be a positive integer.");
        GridPosition = newGridPosition;
    }
}