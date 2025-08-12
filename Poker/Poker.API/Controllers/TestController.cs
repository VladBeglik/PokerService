#if DEBUG
using Microsoft.AspNetCore.Mvc;
using NodaTime;
using Npgsql;
using Poker.App.Infrastructure;
using Poker.App.Lobbies.Commands;
using Poker.Domain;
using Poker.Domain.Enitities;

namespace Poker.API.Controllers;

public class TestController : MediatorController
{
    readonly IPokerDbContext _ctx;
    

    public TestController(IPokerDbContext ctx)
    {
        _ctx = ctx;
    }

    [HttpPost("join")]
    public async Task<ActionResult> Sync(JoinLobbyCommand r)
    {
        await Mediator.Send(r);
        return NoContent();
    }


    [HttpPost("sync")]
    public async Task<ActionResult> Sync(string lobbyDb, string oldDb)
    {
        //await SyncActivePerms(oldDb);
        //await SyncUserAssociations(oldDb);
        await SyncLobbies(lobbyDb);
        await _ctx.SaveChangesAsync();
        return NoContent();
    }

    private async Task SyncActivePerms(string oldDb)
    {
        await using var conn = new NpgsqlConnection(oldDb);
        await conn.OpenAsync();
        var getActivePerms = "SELECT \"active_permission_id\" , \"user_id\", \"association_id\" ,\"permission_id\", \"role_scope\" FROM public.\"active_permissions\"";

        var list = new List<ActivePermission>();

        await using (var cmd = new NpgsqlCommand(getActivePerms, conn))
        {
            using var reader = await cmd.ExecuteReaderAsync();

            while (reader.Read())
            {
                var activePermission = new ActivePermission
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.GetString(1),
                    AssociationId = !reader.IsDBNull(2) ? reader.GetInt32(2) : null,
                    PermissionId = reader.GetInt32(3),
                    RoleScope = (RoleScope)reader.GetInt32(4)
                };
                list.Add(activePermission);
            }
        }
        _ctx.ActivePermissions.AddRange(list);
    }

    private async Task SyncUserAssociations(string oldDb)
    {
        await using var conn = new NpgsqlConnection(oldDb);
        await conn.OpenAsync();
        var getActivePerms = "SELECT \"user_id\", \"vpip_percent\" ,\"association_id\" FROM public.\"player_stats\"";

        await using (var cmd = new NpgsqlCommand(getActivePerms, conn))
        {
            using var reader = await cmd.ExecuteReaderAsync();

            while (reader.Read())
            {
                var userAssociation = new UserAssociation
                {
                    UserId = reader.GetGuid(0).ToString(),
                    VpipPercent = reader.GetDouble(1),
                    AssociationId = !reader.IsDBNull(2) ? reader.GetInt32(2) : null,
                };
                _ctx.UserAssociations.Add(userAssociation);
            }
        }
    }

    private async Task SyncLobbies(string lobbyDb)
    {
        await using var conn = new NpgsqlConnection(lobbyDb);
        await conn.OpenAsync();
        var getActivePerms = @"SELECT
            ""lobby_id"", ""action_time"" ,""association_id"", ""big_blind"",
            ""small_blind"", ""buy_in_max"", ""buy_in_min"", ""calltime"",
            ""creator_id"",""end_date_time"", ""extensions_per_hour_count"",""game_type"",
            ""hands_thrershold"",""password"", ""v_pip_level"",""life_time"",
            ""max_players_count"",""rake_value"", ""rake_type"",""start_date_time"",
            ""min_v_pip"",""is_auto_recreated"", ""is_deleted"",""is_email_restriction"",
            ""is_gps_restriction"",""is_ip_restriction"", ""is_rebuy_in_allowed"",""players_count_for_auto_start"",
            ""rebuy_on_request"",""rounds_count_before_closing"", ""is_rebuy_in_allowed"",""players_count_for_auto_start""
        FROM public.lobbies l
        WHERE l.game_type = 1 AND l.is_deleted = false";

        await using (var cmd = new NpgsqlCommand(getActivePerms, conn))
        {
            var x = cmd.CommandText;
            using var reader = await cmd.ExecuteReaderAsync();

            while (reader.Read())
            {
                var lobby = new Lobby
                {
                    Id = reader.GetInt32(0),
                    ActionTime = reader.GetInt32(1),
                    AssociationId = !reader.IsDBNull(2) ? reader.GetInt32(2) : null,
                    BigBlind = reader.GetDecimal(3),
                    SmallBlind = reader.GetDecimal(4),
                    BuyInMax = reader.GetDecimal(5),
                    BuyInMin = reader.GetDecimal(6),
                    Calltime = reader.GetInt32(7),
                    CreatorId = reader.GetString(8),
                    EndDateTime = !reader.IsDBNull(9) ? LocalDateTime.FromDateTime(reader.GetDateTime(9)) : null,
                    ExtensionsPerHourCount = reader.GetInt32(10),
                    GameType = (GameTypeSys)reader.GetInt32(11),
                    HandsThrershold = !reader.IsDBNull(12) ? reader.GetInt32(12) : null,
                    Password = !reader.IsDBNull(13) ? reader.GetString(13) : null,
                    VPipLevel = !reader.IsDBNull(14) ? reader.GetInt32(14) : 0,
                    LifeTime = reader.GetInt32(15),
                    MaxPlayersCount = reader.GetInt32(16),
                    RakeValue = reader.GetInt32(17),
                    RakeType = (RakeType)reader.GetInt32(18),
                    StartDateTime = LocalDateTime.FromDateTime(reader.GetDateTime(19)),
                    MinVPip = reader.GetInt32(20),
                    IsAutoRecreated = reader.GetBoolean(21),
                    IsDeleted = reader.GetBoolean(22),
                    IsEmailRestriction = reader.GetBoolean(23),
                    IsGPSRestriction = reader.GetBoolean(24),
                    IsIpRestriction = reader.GetBoolean(25),
                    IsRebuyInAllowed = reader.GetBoolean(26),
                    PlayersCountForAutoStart = reader.GetInt32(27),
                    RebuyOnRequest = reader.GetBoolean(28),
                    RoundsCountBeforeClosing = reader.GetInt32(29),
                };
                _ctx.Lobbies.Add(lobby);
            }
        }
    }
}
#endif
