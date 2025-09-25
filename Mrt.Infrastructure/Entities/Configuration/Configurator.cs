using Microsoft.EntityFrameworkCore;

namespace Mrt.Infrastructure.Entities.Configuration;

public static class Configurator
{
    public static ModelBuilder ConfigureEntities(this ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Configurator).Assembly);
        return modelBuilder;
    }
}