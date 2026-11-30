using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;

public sealed class MySqlDesignTimeFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args) => new(
        new DbContextOptionsBuilder<AppDbContext>()
            .UseMySQL("Server=localhost;Database=kinemo;User=kinemo;Password=design-time-only;")
            .Options);
}
