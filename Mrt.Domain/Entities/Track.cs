namespace Mrt.Domain.Entities;

public class Track
{
    private Track () {}
    
    public Guid Id { get; private set; }
    
    public Organisation Organisation { get; private set; }
    public Guid OrganisationId { get; private set; }
    
    public string Name { get; private set; }
    public string Location { get; private set; }

    public ICollection<TrackLayout> Layouts { get; private set; } = [];
    
    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Track name cannot be null or empty.", nameof(name));
        Name = name;
    }
    
    public void UpdateLocation(string location)
    {
        if (string.IsNullOrWhiteSpace(location)) throw new ArgumentException("Track location cannot be null or empty.", nameof(location));
        Location = location;
    }
    
    public static Track Create(Guid organisationId, string name, string location)
    {
        if (organisationId == Guid.Empty) throw new ArgumentException("Organisation ID cannot be empty.", nameof(organisationId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Track name cannot be null or empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(location)) throw new ArgumentException("Track location cannot be null or empty.", nameof(location));
        
        return new Track
        {
            Id = Guid.NewGuid(),
            OrganisationId = organisationId,
            Name = name,
            Location = location
        };
    }
    
    public void AddLayout(string name, float lengthMeters, TrackLayout.TrackDirection direction)
    {
        var layout = TrackLayout.Create(Id, name, lengthMeters, direction);
        Layouts.Add(layout);
    }
    
    public void UpdateOrganisation(Guid organisationId)
    {
        if (organisationId == Guid.Empty) throw new ArgumentException("Organisation ID cannot be empty.", nameof(organisationId));
        OrganisationId = organisationId;
    }
}