using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Poker.Domain;

namespace Poker.Persistence.Configurations;

public class SessionsConfiguration : IEntityTypeConfiguration<Session>
{
    public void Configure(EntityTypeBuilder<Session> builder)
    {
        builder
            .HasKey(x => x.Id);

        builder
            .Property(e => e.Id)
            .HasColumnName("session_id");

        builder.ToTable(_ => _.HasComment("Сессии"));

        builder
            .Property(e => e.LobbyId)
            .HasComment("Идентификтор лобби");

        builder
            .HasOne(_ => _.Lobby)
            .WithMany()
            .HasForeignKey(_ => _.LobbyId)
            .OnDelete(DeleteBehavior.Cascade);

        builder
            .HasIndex(_ => new { _.UserId, _.LobbyId, _.IsDeleted })
            .HasFilter("is_deleted = false")
            .IsUnique();
    }
}
