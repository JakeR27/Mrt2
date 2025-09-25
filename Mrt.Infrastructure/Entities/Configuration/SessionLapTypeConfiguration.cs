using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mrt.Domain.Entities;

namespace Mrt.Infrastructure.Entities.Configuration;

public class SessionLapTypeConfiguration : IEntityTypeConfiguration<SessionLap>
{
    public void Configure(EntityTypeBuilder<SessionLap> builder)
    {
        builder.HasKey(sl => sl.Id);
        builder.Property(sl => sl.SessionId).IsRequired();
        builder.Property(sl => sl.CompetitorNumber).IsRequired();
        builder.Property(sl => sl.Laptime).IsRequired();
        builder.Property(sl => sl.LapNumber).IsRequired();
        builder.Property(sl => sl.DriverId).IsRequired(false);

        builder
            .HasOne(sl => sl.Session)
            .WithMany(s => s.Laps)
            .HasForeignKey(sl => sl.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Index to ensure unique lap numbers per competitor per session
        builder.HasIndex(sl => new { sl.SessionId, sl.CompetitorNumber, sl.LapNumber })
               .IsUnique();
    }
}
