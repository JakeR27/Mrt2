namespace Mrt.Domain.Entities;

public class Team
{
    private Team() {}
    
    public Guid Id { get; private set; }
    
    public Organisation Organisation { get; private set; }
    public Guid OrganisationId { get; private set; }
    
    public string Name { get; private set; }
    public string Colour { get; private set; }
    
    public static Team Create(Guid organisationId, string name, string colour)
    {
        if (organisationId == Guid.Empty) throw new ArgumentException("Organisation ID cannot be empty.", nameof(organisationId));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Team name cannot be null or empty.", nameof(name));
        if (string.IsNullOrWhiteSpace(colour)) throw new ArgumentException("Team colour cannot be null or empty.", nameof(colour));
        
        return new Team
        {
            Id = Guid.NewGuid(),
            OrganisationId = organisationId,
            Name = name,
            Colour = colour
        };
    }
    
    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Team name cannot be null or empty.", nameof(name));
        Name = name;
    }
    
    public void UpdateColour(string colour)
    {
        if (string.IsNullOrWhiteSpace(colour)) throw new ArgumentException("Team colour cannot be null or empty.", nameof(colour));
        Colour = colour;
    }
    
    public void ChangeOrganisation(Guid organisationId)
    {
        if (organisationId == Guid.Empty) throw new ArgumentException("Organisation ID cannot be empty.", nameof(organisationId));
        OrganisationId = organisationId;
    }
}