using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mrt.Domain.Entities;

namespace Mrt.Infrastructure.Entities.Configuration;

public class SessionCompetitorTypeConfiguration : IEntityTypeConfiguration<SessionCompetitor>
{
    public void Configure(EntityTypeBuilder<SessionCompetitor> builder)
    {
        builder.HasKey(sc => sc.Id);
        builder.Property(sc => sc.SessionId).IsRequired();
        builder.Property(sc => sc.CompetitorNumber).IsRequired();
        builder.Property(sc => sc.TeamId).IsRequired(false);

        builder
            .HasOne(sc => sc.Session)
            .WithMany(s => s.Competitors)
            .HasForeignKey(sc => sc.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(sc => sc.Team)
            .WithMany()
            .HasForeignKey(sc => sc.TeamId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder
            .HasMany(sc => sc.Members)
            .WithOne(m => m.SessionCompetitor)
            .HasForeignKey(m => m.SessionCompetitorId)
            .OnDelete(DeleteBehavior.Cascade);

        // Index to ensure unique competitor numbers per session
        builder.HasIndex(sc => new { sc.SessionId, sc.CompetitorNumber })
               .IsUnique();
    }
}
