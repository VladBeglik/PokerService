using Poker.App.Lobbies.Commands;
using Poker.Domain;

namespace Poker.App.Lobbies.Infrastructure;

public static class BetExtensions
{
    public static bool CheckPreBetAndGenerateMakeBetCommand(Round round, RoundPlayer roundPlayer, PreBet? preBet, out MakeBetCommand makeBetCommand)
    {
        makeBetCommand = new MakeBetCommand
        {
            UserId = roundPlayer.UserId,
            FixedBet = preBet?.FixedBet,
            LobbyId = round.LobbyId,
            MoveId = round.CurrMoveId,
        };
        if (preBet == default || round.CurrMoveId != preBet.MoveId)
            return false;
        switch (preBet.ActionType)
        {
            case PlayerActionType.WillBeFoldOrCheck when round.MaxFixedBet != roundPlayer.FixedBet:
            case PlayerActionType.WillBeFold:
                makeBetCommand.PlayerActionType = PlayerActionType.Fold;
                break;
            case PlayerActionType.WillBeCallAnyway when round.MaxFixedBet > roundPlayer.FixedBet:
                makeBetCommand.PlayerActionType = PlayerActionType.Call;
                break;
            case PlayerActionType.WillBeFoldOrCheck when round.MaxFixedBet == roundPlayer.FixedBet:
            case PlayerActionType.WillBeCheck when round.MaxFixedBet == roundPlayer.FixedBet:
                makeBetCommand.PlayerActionType = PlayerActionType.Check;
                break;
            case PlayerActionType.WillBeCall when round.MaxFixedBet == preBet.FixedBet:
                makeBetCommand.PlayerActionType = PlayerActionType.Call;
                break;
            default:
                return false;
        }
        return true;
    }

    ///// <summary>
    ///// Принять ставку текущего игрока
    ///// </summary>
    //public static void AcceptBet(PlayerState player, NoLimitHoldemRound round)
    //{
    //    if (player.IsBetAccepted || player.ActionType == PlayerActionType.Fold || player.ActionType == PlayerActionType.AllIn)
    //        return;

    //    player.PlayerTurn = false;
    //    player.IsBetAccepted = true;
    //    var maxPot = round.MaxPotOfOneOfPlayers;

    //    var amount = 0M;
    //    var actionType = default(PlayerActionType);
    //    var preBet = player.PreBet;

    //    if(player.IsLeave && player.ActionType != PlayerActionType.Fold)
    //    {
    //        actionType = PlayerActionType.Fold;
    //    }
    //    else if(preBet != null)
    //    {
    //        if (player.PassiveRoundsCount != 0)
    //            player.PassiveRoundsCount = 0;

    //        actionType = preBet.ActionType;

    //        amount = decimal.Round(preBet.BetAmount, 0, MidpointRounding.ToZero);
    //    }

    //    player.PreBet = null;

    //    switch (actionType)
    //    {
    //        case PlayerActionType.Check or PlayerActionType.WillBeFoldOrCheck or PlayerActionType.None when maxPot == player.Pot:
    //            actionType = PlayerActionType.Check;
    //            amount = 0;
    //            break;
    //        case PlayerActionType.Call or PlayerActionType.WillBeCall when amount + player.Pot == maxPot && player.Stack >= amount:
    //            break;
    //        //TODO: необходима валидация PlayerActionType.Bet
    //        case PlayerActionType.Raise or PlayerActionType.Bet when player.Pot + amount > maxPot && amount < player.Stack:
    //            break;
    //        case PlayerActionType.AllIn or PlayerActionType.Call:
    //            actionType = PlayerActionType.AllIn;
    //            amount = decimal.Round(player.Stack, 0,  MidpointRounding.ToZero);
    //            break;
    //        case PlayerActionType.Fold or PlayerActionType.WillBeFold:
    //            actionType = PlayerActionType.Fold;
    //            amount = 0;
    //            break;
    //        case PlayerActionType.WillBeCallAnyway:
    //            if (player.Pot == maxPot)
    //            {
    //                actionType = PlayerActionType.Check;
    //                amount = 0;
    //            }
    //            else if (player.Stack <= maxPot - player.Pot)
    //            {
    //                amount = decimal.Round(player.Stack, 0, MidpointRounding.ToZero);
    //                actionType = PlayerActionType.AllIn;
    //            }
    //            else
    //            {
    //                actionType = PlayerActionType.Call;
    //                amount = maxPot - player.Pot;
    //            }
    //            break;
    //        default:
    //            actionType = player.Pot == maxPot
    //                ? PlayerActionType.Check
    //                : PlayerActionType.Fold;
    //            break;
    //    }
    //    if(player.ActionType == PlayerActionType.Fold)
    //    {
    //        amount = 0;
    //    }
    //    else if (amount != 0 && player.Stack - amount < 1M)
    //    {
    //        actionType = PlayerActionType.AllIn;
    //        amount = decimal.Round(player.Stack, 0, MidpointRounding.ToZero);
    //    }

    //    round.Pot += amount;

    //    player.ActionType = actionType;
    //    player.Bet = amount;
    //    player.Pot += amount;
    //    player.RoundStageBet += amount;
    //    player.Stack -= amount;

    //    if(round.MaxPotOfOneOfPlayers < player.Pot)
    //    {
    //        round.MaxPotOfOneOfPlayers = player.Pot;
    //        DropBets(round.Players.Where(x => x.UserId != player.UserId));
    //    }
    //}

    //private static void DropBets(IEnumerable<PlayerState> playerStates, bool isStartingRoundStage = false)
    //{
    //    foreach (var player in playerStates)
    //    {
    //        if (isStartingRoundStage)
    //            player.RoundStageBet = default;

    //        if (player.ActionType == PlayerActionType.Fold
    //            || player.ActionType == PlayerActionType.AllIn)
    //            continue;
    //        player.PlayerTurn = false;
    //        player.ActionType = default;

    //        if (player.PreBet != null
    //            && player.PreBet.ActionType != PlayerActionType.WillBeCallAnyway
    //            && player.PreBet.ActionType != PlayerActionType.WillBeFoldOrCheck)
    //            player.PreBet = default;
    //        player.ActionType = default;
    //        player.IsBetAccepted = false;
    //        player.Bet = default;
    //        player.StartDateTimeOfBet = default;

    //    }
    //}

    //public static void ClearBetState(this PlayerState player)
    //{
    //    player.StartDateTimeOfBet = default;
    //    player.PreBet = default;
    //    if (player.ActionType != PlayerActionType.Fold
    //        && player.ActionType != PlayerActionType.AllIn
    //        && !player.IsLeave
    //        && player.ActionType != PlayerActionType.Call
    //        && player.ActionType != PlayerActionType.Check
    //        && player.ActionType != PlayerActionType.BigBlind
    //        && player.ActionType != PlayerActionType.SmallBlind
    //        && player.ActionType != PlayerActionType.UnqueueBigBlind
    //        && player.ActionType != PlayerActionType.Bet
    //        && player.ActionType != PlayerActionType.Raise)
    //    {
    //        player.PlayerTurn = false;
    //        player.Bet = default;
    //        player.ActionType = default;
    //    }
    //}
}
