using Microsoft.EntityFrameworkCore;
using Poker.App.Infrastructure;
using Poker.App.NoLImitHoldem.Models;
using Poker.Domain;

namespace Poker.App.NoLImitHoldem.Notifications;
public class NoLimitHoldemLobbyCreatedNotification : INotificationHandler<NoLimitHoldemLobbyDto>
{
    readonly IPokerDbContext _ctx;

    #region ctor
    public NoLimitHoldemLobbyCreatedNotification(IPokerDbContext ctx)
    {
        _ctx = ctx;
    }
    #endregion

    public async Task Handle(NoLimitHoldemLobbyDto n, CancellationToken cancellationToken)
    {
        if (await _ctx.Lobbies.AnyAsync(_ => _.Id == n.Id))
            return;

        var lobby = new Lobby
        {
            Id = n.Id,
            ActionTime = n.ActionTime,
            AssociationId = n.ClubId ?? n.AllianceId,
            BigBlind = n.BigBlind,
            BuyInMax = n.BuyInMax,
            BuyInMin = n.BuyInMin,
            Calltime = n.Calltime,
            CreatorId = n.CreatorId,
            EndDateTime = n.EndDateTime,
            ExtensionsPerHourCount = n.ExtensionsPerHourCount,
            VPipLevel = n.VPipLevel,
            StartDateTime = n.StartDateTime,
            IsDeleted = n.IsDeleted,
            IsAutoRecreated = n.IsAutoRecreated,
            SmallBlind = n.SmallBlind,
            MaxPlayersCount = n.MaxPlayersCount,
            HandsThrershold = n.HandsThrersHold,
            IsEmailRestriction = n.IsEmailRestriction,
            IsGPSRestriction = n.IsGpsRestriction,
            IsIpRestriction = n.IsIpRestriction,
            IsRebuyInAllowed = n.IsRebuyInAllowed,
            MinVPip = n.MinVPip,
            Password = n.Password,
            PlayersCountForAutoStart = n.PlayersCountForAutoStart,
            RakeType = (RakeType)n.RakeType,
            RakeValue = n.RakeValue,
            RebuyOnRequest = n.RebuyOnRequerst,
            RoundsCountBeforeClosing = n.RoundsCountBeforeClosing,
            GameType = GameTypeSys.NoLimitHoldem,
            IsStraddleAllowed            = n.IsStraddleAllowed,
            IsMississippiStraddleAllowed = n.IsMississippiStraddleAllowed,
        };

        _ctx.Lobbies.Add(lobby);

        await _ctx.SaveChangesAsync();
    }
}
