using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Poker.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddStraddlesToLobbydev : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "straddle",
                table: "lobbies");

            migrationBuilder.AddColumn<bool>(
                name: "is_mississippi_straddle_allowed",
                table: "lobbies",
                type: "boolean",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "is_straddle_allowed",
                table: "lobbies",
                type: "boolean",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_mississippi_straddle_allowed",
                table: "lobbies");

            migrationBuilder.DropColumn(
                name: "is_straddle_allowed",
                table: "lobbies");

            migrationBuilder.AddColumn<int>(
                name: "straddle",
                table: "lobbies",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }
    }
}
