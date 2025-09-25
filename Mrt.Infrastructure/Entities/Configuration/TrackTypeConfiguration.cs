using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mrt.Domain.Entities;

namespace Mrt.Infrastructure.Entities.Configuration;

public class TrackTypeConfiguration : IEntityTypeConfiguration<Track>
{
    public void Configure(EntityTypeBuilder<Track> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).IsRequired();
        builder.Property(t => t.Location).IsRequired();
        builder.Property(t => t.OrganisationId).IsRequired();

        builder
            .HasOne(t => t.Organisation)
            .WithMany(o => o.Tracks)
            .HasForeignKey(t => t.OrganisationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(t => t.Layouts)
            .WithOne(l => l.Track)
            .HasForeignKey(l => l.TrackId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
