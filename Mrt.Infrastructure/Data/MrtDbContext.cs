using Microsoft.EntityFrameworkCore;
using Mrt.Domain.Entities;
using Mrt.Infrastructure.Entities.Configuration;

namespace Mrt.Infrastructure.Data;

public class MrtDbContext : DbContext
{
    public MrtDbContext(DbContextOptions<MrtDbContext> options) : base(options)
    {
    }

    public DbSet<Driver> Drivers { get; set; }
    public DbSet<Organisation> Organisations { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<SessionCompetitor> SessionCompetitors { get; set; }
    public DbSet<SessionCompetitorMember> SessionCompetitorMembers { get; set; }
    public DbSet<SessionGrid> SessionGrids { get; set; }
    public DbSet<SessionLap> SessionLaps { get; set; }
    public DbSet<SessionResult> SessionResults { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<Track> Tracks { get; set; }
    public DbSet<TrackLayout> TrackLayouts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Apply all entity type configurations
        modelBuilder.ApplyConfiguration(new DriverTypeConfiguration());
        modelBuilder.ApplyConfiguration(new OrganisationTypeConfiguration());
        modelBuilder.ApplyConfiguration(new SessionTypeConfiguration());
        modelBuilder.ApplyConfiguration(new SessionCompetitorTypeConfiguration());
        modelBuilder.ApplyConfiguration(new SessionCompetitorMemberTypeConfiguration());
        modelBuilder.ApplyConfiguration(new SessionGridTypeConfiguration());
        modelBuilder.ApplyConfiguration(new SessionLapTypeConfiguration());
        modelBuilder.ApplyConfiguration(new SessionResultTypeConfiguration());
        modelBuilder.ApplyConfiguration(new TeamTypeConfiguration());
        modelBuilder.ApplyConfiguration(new TrackTypeConfiguration());
        modelBuilder.ApplyConfiguration(new TrackLayoutTypeConfiguration());
    }
}
