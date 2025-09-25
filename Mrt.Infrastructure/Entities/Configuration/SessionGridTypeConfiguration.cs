using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Mrt.Domain.Entities;

namespace Mrt.Infrastructure.Entities.Configuration;

public class SessionGridTypeConfiguration : IEntityTypeConfiguration<SessionGrid>
{
    public void Configure(EntityTypeBuilder<SessionGrid> builder)
    {
        builder.HasKey(sg => sg.Id);
        builder.Property(sg => sg.SessionId).IsRequired();
        builder.Property(sg => sg.CompetitorNumber).IsRequired();
        builder.Property(sg => sg.GridPosition).IsRequired();

        builder
            .HasOne(sg => sg.Session)
            .WithMany(s => s.Grids)
            .HasForeignKey(sg => sg.SessionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        // Index to ensure unique grid positions and competitor numbers per session
        builder.HasIndex(sg => new { sg.SessionId, sg.CompetitorNumber })
               .IsUnique();
        
        builder.HasIndex(sg => new { sg.SessionId, sg.GridPosition })
               .IsUnique();
    }
}
