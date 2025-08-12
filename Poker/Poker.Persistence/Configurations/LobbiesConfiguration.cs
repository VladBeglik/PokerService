using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Poker.Domain;

namespace Poker.Persistence.Configurations;

public class LobbiesConfiguration : IEntityTypeConfiguration<Lobby>
{
    public void Configure(EntityTypeBuilder<Lobby> builder)
    {
        builder
            .ToTable("lobbies", _ => _.HasComment("Лобби"));

        builder
            .HasKey(x => x.Id);

        builder.Property(e => e.Id)
            .HasColumnName("lobby_id");

        builder
            .Property(e => e.EndDateTime)
            .HasComment("Время закрытия лобби");

        builder
            .Property(e => e.IsAutoRecreated)
            .HasDefaultValue(true)
            .HasComment("Признак переоткрытия");
    }
}
