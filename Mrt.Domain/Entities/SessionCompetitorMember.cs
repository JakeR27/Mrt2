namespace Mrt.Domain.Entities;

public class SessionCompetitorMember
{
    private SessionCompetitorMember() {}

    public Guid Id { get; private set; }
    public Guid SessionCompetitorId { get; private set; }
    public SessionCompetitor SessionCompetitor { get; private set; }

    public Driver Driver { get; private set; }
    public Guid DriverId { get; private set; }

    public static SessionCompetitorMember Create(Guid sessionCompetitorId, Guid driverId)
    {
        if (sessionCompetitorId == Guid.Empty) throw new ArgumentException("Session competitor ID cannot be empty.", nameof(sessionCompetitorId));
        if (driverId == Guid.Empty) throw new ArgumentException("Driver ID cannot be empty.", nameof(driverId));

        return new SessionCompetitorMember
        {
            Id = Guid.NewGuid(),
            SessionCompetitorId = sessionCompetitorId,
            DriverId = driverId
        };
    }
}