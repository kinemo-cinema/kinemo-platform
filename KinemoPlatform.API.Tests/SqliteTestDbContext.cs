using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace KinemoPlatform.API.Tests;

// SQLite has no native DateTimeOffset comparisons. Preserve UTC ordering in the test store.
public sealed class SqliteTestDbContext(DbContextOptions<SqliteTestDbContext> options) : AppDbContext(options)
{
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        var converter = new ValueConverter<DateTimeOffset, long>(
            value => value.UtcTicks, value => new DateTimeOffset(value, TimeSpan.Zero));
        var slot = builder.Entity<KinemoPlatform.API.Scheduling.Domain.Model.Aggregates.Show>().ComplexProperty(show => show.TimeSlot);
        slot.Property(value => value.StartDateTime).HasConversion(converter);
        slot.Property(value => value.EndDateTime).HasConversion(converter);
        foreach (var property in builder.Model.GetEntityTypes().SelectMany(entity => entity.GetProperties()))
            if ((Nullable.GetUnderlyingType(property.ClrType) ?? property.ClrType) == typeof(DateTimeOffset))
                property.SetValueConverter(converter);
    }
}
