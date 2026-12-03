namespace MyGardenPlanner2026.Tests.Unit.Services.Account;

using Microsoft.EntityFrameworkCore;
using MyGardenPlanner2026.Infrastructure.Data;

/// <summary>Tid, som en test kan rykke frem.</summary>
internal sealed class MutableTimeProvider(DateTimeOffset start) : TimeProvider
{
    private DateTimeOffset now = start;

    public override DateTimeOffset GetUtcNow() => now;

    public void Advance(TimeSpan by) => now += by;
}

internal sealed class PlannerContextFactory(DbContextOptions<PlannerDbContext> options) : IDbContextFactory<PlannerDbContext>
{
    public PlannerDbContext CreateDbContext() => new(options);
}