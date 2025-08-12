using Microsoft.EntityFrameworkCore;
using Poker.App.Infrastructure;
using Poker.App.Users.Models;
using Poker.Domain;

namespace Poker.App.NoLImitHoldem.Notifications;


public class VpipUpdatedNotificationHandler : INotificationHandler<VpipUpdatedDto>
{
    #region Fields
    readonly IPokerDbContext _ctx;
    #endregion

    #region Ctor
    public VpipUpdatedNotificationHandler(IPokerDbContext ctx)
    {
        _ctx = ctx;
    }
    #endregion


    public async Task Handle(VpipUpdatedDto n, CancellationToken ct)
    {
        var userAsociation = await _ctx.UserAssociations
            .Where(x => x.UserId == n.UserId && x.AssociationId == n.AssociationId)
            .FirstOrDefaultAsync(ct);

        if (userAsociation == default)
        {
            _ctx.UserAssociations.Add(new UserAssociation
            {
                UserId = n.UserId,
                VpipPercent = n.VpipPercent,
                AssociationId = n.AssociationId
            });
        }
        else
        {
            userAsociation.VpipPercent = n.VpipPercent;
        }

        await _ctx.SaveChangesAsync(ct);
    }
}
