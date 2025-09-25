namespace Mrt.Domain.Entities;

public class Organisation
{
    private Organisation() {}
    
    public Guid Id { get; private set; }
    
    public Organisation? ParentOrganisation { get; private set; }
    public Guid? ParentOrganisationId { get; private set; }
    
    public string Name { get; private set; }
    public string Notes { get; private set; }
    
    public ICollection<Organisation> ChildOrganisations { get; private set; } = [];
    public ICollection<Track> Tracks { get; private set; } = [];
    public ICollection<Team> Teams { get; private set; } = [];
    
    public static Organisation Create(string name, string notes = "", Guid? parentOrganisationId = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Organisation name cannot be null or empty.", nameof(name));
        
        return new Organisation
        {
            Id = Guid.NewGuid(),
            Name = name,
            Notes = notes,
            ParentOrganisationId = parentOrganisationId
        };
    }
    
    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Organisation name cannot be null or empty.", nameof(name));
        Name = name;
    }
    
    public void UpdateNotes(string notes)
    {
        Notes = notes;
    }
}