using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mrt.Domain.Entities;

namespace Mrt.Infrastructure.Entities.Configuration;

public class OrganisationTypeConfiguration : IEntityTypeConfiguration<Organisation>
{
    public void Configure(EntityTypeBuilder<Organisation> builder)
    {
        builder.HasKey(o => o.Id);
        builder.Property(o => o.Name);
        builder.Property(o => o.Notes);

        builder
            .HasOne(o => o.ParentOrganisation)
            .WithMany(o => o.ChildOrganisations)
            .HasForeignKey(o => o.ParentOrganisationId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.NoAction);

        builder
            .HasMany(o => o.Tracks)
            .WithOne(t => t.Organisation)
            .HasForeignKey(t => t.OrganisationId)
            .OnDelete(DeleteBehavior.Restrict);

        builder
            .HasMany(o => o.Teams)
            .WithOne(t => t.Organisation)
            .HasForeignKey(t => t.OrganisationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}