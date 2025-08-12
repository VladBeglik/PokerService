using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Poker.Domain;

namespace Poker.Persistence.Configurations;

public class KafkaNotificationConfiguration : IEntityTypeConfiguration<KafkaNotification>
{
    public void Configure(EntityTypeBuilder<KafkaNotification> builder)
    {
        builder
            .HasKey(x => new { x.Key, x.Type });
    }
}
