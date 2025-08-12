using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Poker.Domain;
using Poker.Domain.Enitities;

namespace Poker.App.Infrastructure;

public interface IPokerDbContext
{
    DbSet<ActivePermission> ActivePermissions { get; set; }

    DbSet<Session> Sessions { get; set; }
    DbSet<KafkaNotification> KafkaNotifications { get; set; }
    DbSet<Lobby> Lobbies { get; set; }
    DbSet<UserAssociation> UserAssociations { get; set; }
    Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken token = default);

    IExecutionStrategy CreateExecutionStrategy();
}
