using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Poker.Domain.Enitities;

namespace Poker.Persistence.Configurations;

public class ActivePermissionsConfiguration : IEntityTypeConfiguration<ActivePermission>
{
    public void Configure(EntityTypeBuilder<ActivePermission> builder)
    {
        builder.ToTable(_ => _.HasComment("Разрешения пользователя"));

        builder
            .HasKey(_ => _.Id);

        builder
            .HasIndex(_ => _.UserId);

        builder
            .Property(_ => _.Id)
            .HasColumnName("active_permission_id")
            .HasComment("Идентификатор");

        builder
            .Property(_ => _.UserId)
            .HasComment("Идентификатор пользователя");

        builder
            .Property(_ => _.AssociationId)
            .HasComment("Идентификатор объединения");

        builder
            .Property(_ => _.RoleScope)
            .HasComment("Область действия роли");
    }
}
