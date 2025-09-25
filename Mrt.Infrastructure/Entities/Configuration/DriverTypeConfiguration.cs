using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mrt.Domain.Entities;

namespace Mrt.Infrastructure.Entities.Configuration;

public class DriverTypeConfiguration : IEntityTypeConfiguration<Driver>
{
    public void Configure(EntityTypeBuilder<Driver> builder)
    {
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Name).IsRequired();
        builder.Property(d => d.DateOfBirth).IsRequired();

        builder
            .HasMany(d => d.Participations)
            .WithOne(d => d.Driver)
            .HasForeignKey(d => d.DriverId);
    }
}