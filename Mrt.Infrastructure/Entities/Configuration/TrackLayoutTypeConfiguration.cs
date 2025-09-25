using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mrt.Domain.Entities;

namespace Mrt.Infrastructure.Entities.Configuration;

public class TrackLayoutTypeConfiguration : IEntityTypeConfiguration<TrackLayout>
{
    public void Configure(EntityTypeBuilder<TrackLayout> builder)
    {
        builder.HasKey(tl => tl.Id);
        builder.Property(tl => tl.Name).IsRequired();
        builder.Property(tl => tl.LengthMeters).IsRequired();
        builder.Property(tl => tl.Direction).IsRequired();
        builder.Property(tl => tl.TrackId).IsRequired();

        builder
            .HasOne(tl => tl.Track)
            .WithMany(t => t.Layouts)
            .HasForeignKey(tl => tl.TrackId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasMany(tl => tl.Sessions)
            .WithOne(s => s.Layout)
            .HasForeignKey(s => s.LayoutId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
