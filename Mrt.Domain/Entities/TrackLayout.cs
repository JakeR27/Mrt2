namespace Mrt.Domain.Entities;

public class TrackLayout
{
    private TrackLayout() {}
    
    public Guid Id { get; private set; }
    public Guid TrackId { get; private set; }
    public Track Track { get; private set; }
    
    public string Name { get; private set; }
    public float LengthMeters { get; private set; }

    public TrackDirection Direction { get; private set; }
    
    public ICollection<Session> Sessions { get; private set; } = [];

    public static TrackLayout Create(Guid trackId, string name, float lengthMeters, TrackDirection direction)
    {
        if (trackId == Guid.Empty) throw new ArgumentException("Track ID cannot be empty.", nameof(trackId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Layout name cannot be null or empty.", nameof(name));
        if (lengthMeters <= 0) throw new ArgumentOutOfRangeException(nameof(lengthMeters), "Layout length must be a positive number.");
        if (!Enum.IsDefined(direction)) throw new ArgumentOutOfRangeException(nameof(direction), "Track direction is not a recognised value.");
        
        return new TrackLayout
        {
            Id = Guid.NewGuid(),
            TrackId = trackId,
            Name = name,
            LengthMeters = lengthMeters,
            Direction = direction
        };
    }
    
    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Layout name cannot be null or empty.", nameof(name));
        Name = name;
    }
    
    public void UpdateLength(float lengthMeters)
    {
        if (lengthMeters <= 0) throw new ArgumentOutOfRangeException(nameof(lengthMeters), "Layout length must be a positive number.");
        LengthMeters = lengthMeters;
    }
    
    public void UpdateDirection(TrackDirection direction)
    {
        if (!Enum.IsDefined(direction)) throw new ArgumentOutOfRangeException(nameof(direction), "Track direction is not a recognised value.");
        Direction = direction;
    }
    
    public enum TrackDirection
    {
        Unknown = 0,
        Clockwise = 1,
        AntiClockwise = 2
    }
}