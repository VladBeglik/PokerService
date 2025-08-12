using Microsoft.EntityFrameworkCore.Migrations;
using NodaTime;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Poker.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "active_permissions",
                columns: table => new
                {
                    activepermissionid = table.Column<int>(name: "active_permission_id", type: "integer", nullable: false, comment: "Идентификатор")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    userid = table.Column<string>(name: "user_id", type: "text", nullable: false, comment: "Идентификатор пользователя"),
                    associationid = table.Column<int>(name: "association_id", type: "integer", nullable: true, comment: "Идентификатор объединения"),
                    rolescope = table.Column<int>(name: "role_scope", type: "integer", nullable: false, comment: "Область действия роли"),
                    permissionid = table.Column<int>(name: "permission_id", type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_active_permissions", x => x.activepermissionid);
                },
                comment: "Разрешения пользователя");

            migrationBuilder.CreateTable(
                name: "kafka_notifications",
                columns: table => new
                {
                    key = table.Column<string>(type: "text", nullable: false),
                    type = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_kafka_notifications", x => new { x.key, x.type });
                });

            migrationBuilder.CreateTable(
                name: "lobbies",
                columns: table => new
                {
                    lobbyid = table.Column<int>(name: "lobby_id", type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    associationid = table.Column<int>(name: "association_id", type: "integer", nullable: true),
                    maxplayerscount = table.Column<int>(name: "max_players_count", type: "integer", nullable: false),
                    lifetime = table.Column<int>(name: "life_time", type: "integer", nullable: false),
                    buyinmin = table.Column<decimal>(name: "buy_in_min", type: "numeric", nullable: false),
                    buyinmax = table.Column<decimal>(name: "buy_in_max", type: "numeric", nullable: false),
                    creatorid = table.Column<string>(name: "creator_id", type: "text", nullable: false),
                    startdatetime = table.Column<LocalDateTime>(name: "start_date_time", type: "timestamp without time zone", nullable: false),
                    enddatetime = table.Column<LocalDateTime>(name: "end_date_time", type: "timestamp without time zone", nullable: true, comment: "Время закрытия лобби"),
                    isdeleted = table.Column<bool>(name: "is_deleted", type: "boolean", nullable: false),
                    isautorecreated = table.Column<bool>(name: "is_auto_recreated", type: "boolean", nullable: false, defaultValue: true, comment: "Признак переоткрытия"),
                    straddle = table.Column<int>(type: "integer", nullable: false),
                    password = table.Column<string>(type: "text", nullable: true),
                    actiontime = table.Column<int>(name: "action_time", type: "integer", nullable: false),
                    bigblind = table.Column<decimal>(name: "big_blind", type: "numeric", nullable: false),
                    rakevalue = table.Column<int>(name: "rake_value", type: "integer", nullable: false),
                    raketype = table.Column<int>(name: "rake_type", type: "integer", nullable: false),
                    smallblind = table.Column<decimal>(name: "small_blind", type: "numeric", nullable: false),
                    minvpip = table.Column<int>(name: "min_v_pip", type: "integer", nullable: false),
                    vpiplevel = table.Column<int>(name: "v_pip_level", type: "integer", nullable: false),
                    handsthrershold = table.Column<int>(name: "hands_thrershold", type: "integer", nullable: true),
                    playerscountforautostart = table.Column<int>(name: "players_count_for_auto_start", type: "integer", nullable: false),
                    extensionsperhourcount = table.Column<int>(name: "extensions_per_hour_count", type: "integer", nullable: false),
                    calltime = table.Column<int>(type: "integer", nullable: false),
                    isgpsrestriction = table.Column<bool>(name: "is_gps_restriction", type: "boolean", nullable: false),
                    isiprestriction = table.Column<bool>(name: "is_ip_restriction", type: "boolean", nullable: false),
                    isemailrestriction = table.Column<bool>(name: "is_email_restriction", type: "boolean", nullable: false),
                    rebuyonrequest = table.Column<bool>(name: "rebuy_on_request", type: "boolean", nullable: false),
                    roundscountbeforeclosing = table.Column<int>(name: "rounds_count_before_closing", type: "integer", nullable: false),
                    isrebuyinallowed = table.Column<bool>(name: "is_rebuy_in_allowed", type: "boolean", nullable: false),
                    gametype = table.Column<int>(name: "game_type", type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lobbies", x => x.lobbyid);
                },
                comment: "Лобби");

            migrationBuilder.CreateTable(
                name: "user_associations",
                columns: table => new
                {
                    userassociationid = table.Column<int>(name: "user_association_id", type: "integer", nullable: false, comment: "Идентификатор")
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    userid = table.Column<string>(name: "user_id", type: "text", nullable: false),
                    associationid = table.Column<int>(name: "association_id", type: "integer", nullable: true),
                    vpippercent = table.Column<double>(name: "vpip_percent", type: "double precision", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_associations", x => x.userassociationid);
                },
                comment: "игроки в объединениях");

            migrationBuilder.CreateTable(
                name: "sessions",
                columns: table => new
                {
                    sessionid = table.Column<string>(name: "session_id", type: "text", nullable: false),
                    userid = table.Column<string>(name: "user_id", type: "text", nullable: false),
                    balancereservedamount = table.Column<decimal>(name: "balance_reserved_amount", type: "numeric", nullable: false),
                    balancesurplusamount = table.Column<decimal>(name: "balance_surplus_amount", type: "numeric", nullable: false),
                    isdeleted = table.Column<bool>(name: "is_deleted", type: "boolean", nullable: false),
                    lobbyid = table.Column<int>(name: "lobby_id", type: "integer", nullable: false, comment: "Идентификтор лобби"),
                    seatnumber = table.Column<int>(name: "seat_number", type: "integer", nullable: true),
                    startdatetime = table.Column<LocalDateTime>(name: "start_date_time", type: "timestamp without time zone", nullable: false),
                    enddatetime = table.Column<LocalDateTime>(name: "end_date_time", type: "timestamp without time zone", nullable: true),
                    updatedat = table.Column<LocalDateTime>(name: "updated_at", type: "timestamp without time zone", nullable: false),
                    difference = table.Column<decimal>(type: "numeric", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_sessions", x => x.sessionid);
                    table.ForeignKey(
                        name: "fk_sessions_lobbies_lobby_id",
                        column: x => x.lobbyid,
                        principalTable: "lobbies",
                        principalColumn: "lobby_id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Сессии");

            migrationBuilder.CreateIndex(
                name: "ix_active_permissions_user_id",
                table: "active_permissions",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_sessions_lobby_id",
                table: "sessions",
                column: "lobby_id");

            migrationBuilder.CreateIndex(
                name: "ix_user_associations_user_id_association_id",
                table: "user_associations",
                columns: new[] { "user_id", "association_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "active_permissions");

            migrationBuilder.DropTable(
                name: "kafka_notifications");

            migrationBuilder.DropTable(
                name: "sessions");

            migrationBuilder.DropTable(
                name: "user_associations");

            migrationBuilder.DropTable(
                name: "lobbies");
        }
    }
}
