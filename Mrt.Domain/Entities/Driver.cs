namespace Mrt.Domain.Entities;

public class Driver
{
    private Driver() {}
    
    public Guid Id { get; private set; }
    
    public string Name { get; private set; }
    public DateOnly DateOfBirth { get; private set; }
    
    public ICollection<SessionCompetitorMember> Participations { get; private set; } = [];
    
    public int Age => DateTime.Now.Year - DateOfBirth.Year - (DateTime.Now.DayOfYear < DateOfBirth.DayOfYear ? 1 : 0);
    
    public static Driver Create(string name, DateOnly dateOfBirth)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Driver name cannot be null or empty.", nameof(name));
        if (dateOfBirth > DateOnly.FromDateTime(DateTime.Now)) throw new ArgumentOutOfRangeException(nameof(dateOfBirth), "Date of birth cannot be in the future.");
        
        return new Driver
        {
            Id = Guid.NewGuid(),
            Name = name,
            DateOfBirth = dateOfBirth
        };
    }
    
    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Driver name cannot be null or empty.", nameof(name));
        Name = name;
    }
}