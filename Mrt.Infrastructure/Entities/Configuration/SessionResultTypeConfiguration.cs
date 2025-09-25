using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mrt.Domain.Entities;

namespace Mrt.Infrastructure.Entities.Configuration;

public class SessionResultTypeConfiguration : IEntityTypeConfiguration<SessionResult>
{
    public void Configure(EntityTypeBuilder<SessionResult> builder)
    {
        builder.HasKey(sr => sr.Id);
        builder.Property(sr => sr.SessionId).IsRequired();
        builder.Property(sr => sr.CompetitorNumber).IsRequired();
        builder.Property(sr => sr.Position).IsRequired();
        builder.Property(sr => sr.Status).IsRequired();

        builder
            .HasOne(sr => sr.Session)
            .WithMany(s => s.Results)
            .HasForeignKey(sr => sr.SessionId)
            .OnDelete(DeleteBehavior.Cascade);

        // Index to ensure unique competitor numbers per session
        builder.HasIndex(sr => new { sr.SessionId, sr.CompetitorNumber })
               .IsUnique();
        
        // Index to ensure unique positions per session (except for DNS/DNF/DSQ which can have same position)
        builder.HasIndex(sr => new { sr.SessionId, sr.Position })
            .IsUnique();
    }
}
