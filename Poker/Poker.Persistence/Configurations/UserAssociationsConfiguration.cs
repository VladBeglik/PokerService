using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Poker.Domain;

namespace Poker.Persistence.Configurations;

public class UserAssociationsConfiguration : IEntityTypeConfiguration<UserAssociation>
{
    public void Configure(EntityTypeBuilder<UserAssociation> builder)
    {
        builder
            .ToTable("user_associations", _ => _.HasComment("игроки в объединениях"));

        builder
            .HasKey(x => x.Id);

        builder
            .HasIndex(x => new { x.UserId, x.AssociationId })
            .IsUnique();

        builder
            .Property(_ => _.Id)
            .HasColumnName("user_association_id")
            .HasComment("Идентификатор");
    }
}
