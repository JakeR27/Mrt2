using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mrt.Domain.Entities;

namespace Mrt.Infrastructure.Entities.Configuration;

public class SessionCompetitorMemberTypeConfiguration : IEntityTypeConfiguration<SessionCompetitorMember>
{
    public void Configure(EntityTypeBuilder<SessionCompetitorMember> builder)
    {
        builder.HasKey(scm => scm.Id);
        builder.Property(scm => scm.SessionCompetitorId).IsRequired();
        builder.Property(scm => scm.DriverId).IsRequired();

        builder
            .HasOne(scm => scm.SessionCompetitor)
            .WithMany(sc => sc.Members)
            .HasForeignKey(scm => scm.SessionCompetitorId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasOne(scm => scm.Driver)
            .WithMany(d => d.Participations)
            .HasForeignKey(scm => scm.DriverId)
            .OnDelete(DeleteBehavior.Restrict);

        // Index to ensure a driver can't be added multiple times to the same session competitor
        builder.HasIndex(scm => new { scm.SessionCompetitorId, scm.DriverId })
               .IsUnique();
    }
}
