using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mrt.Domain.Entities;

namespace Mrt.Infrastructure.Entities.Configuration;

public class TeamTypeConfiguration : IEntityTypeConfiguration<Team>
{
    public void Configure(EntityTypeBuilder<Team> builder)
    {
        builder.HasKey(t => t.Id);
        builder.Property(t => t.Name).IsRequired();
        builder.Property(t => t.Colour).IsRequired();
        builder.Property(t => t.OrganisationId).IsRequired();

        builder
            .HasOne(t => t.Organisation)
            .WithMany(o => o.Teams)
            .HasForeignKey(t => t.OrganisationId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
