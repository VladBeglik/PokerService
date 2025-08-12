using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Poker.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TryFixIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "ix_sessions_user_id_lobby_id_is_deleted",
                table: "sessions",
                columns: new[] { "user_id", "lobby_id", "is_deleted" },
                unique: true,
                filter: "is_deleted = false");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ix_sessions_user_id_lobby_id_is_deleted",
                table: "sessions");
        }
    }
}
