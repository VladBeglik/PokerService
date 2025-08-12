using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Poker.App.Infrastructure;
using Poker.Domain;
using Poker.Domain.Enitities;
using System.Reflection;

namespace Poker.Persistence;

/*
* Migration helper:
*
* PackageManagerConsole:
* Add-Migration {MigrationName} -StartupProject Poker.API -Project Poker.Persistence -Verbose
*/
public class PokerDbContext : DbContext, IPokerDbContext
{
    #region Fields
    private readonly IClock _clock;
    #endregion

    public DbSet<ActivePermission> ActivePermissions { get; set; }
    public DbSet<Session> Sessions { get; set; }

    public DbSet<Lobby> Lobbies { get; set; }
    public DbSet<UserAssociation> UserAssociations { get; set; }
    public DbSet<KafkaNotification> KafkaNotifications { get; set; }

    #region Constructors
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public PokerDbContext()

    {

    }

    public PokerDbContext(DbContextOptions<PokerDbContext> options, IClock clock) : base(options)
    {
        _clock = clock;
    }
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    #endregion

    #region Methods
    public override int SaveChanges()
    {
        SyncTrackableEntities();
        return base.SaveChanges();
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = new CancellationToken())
    {
        SyncTrackableEntities();
        return base.SaveChangesAsync(cancellationToken);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = new CancellationToken())
    {
        SyncTrackableEntities();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }


    private void SyncTrackableEntities()
    {
        foreach (var changedEntity in ChangeTracker.Entries())
        {
            if (changedEntity.Entity is not IUpdatedAtEntity entity)
                continue;

            switch (changedEntity.State)
            {
                case EntityState.Added:
                    entity.UpdatedAt = _clock.GetCurrentInstant().InZone(DateTimeZone.Utc).LocalDateTime;
                    break;
                case EntityState.Modified:
                    entity.UpdatedAt = _clock.GetCurrentInstant().InZone(DateTimeZone.Utc).LocalDateTime;
                    break;
            }
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder
            .ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }

    public Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken token = default)
    {
        return Database.BeginTransactionAsync(token);
    }

    public IExecutionStrategy CreateExecutionStrategy()
    {
        return Database.CreateExecutionStrategy();
    }
    #endregion
}
