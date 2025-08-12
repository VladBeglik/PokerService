using Poker.Domain.Enums;

namespace Poker.App.Infrastructure;

public static class CardExtensions
{
    public static (CardRank cardRank, CardSuit suit) ToRankSuit(this Card card)
    {
        return card switch
        {
            Card.TwoOfClubs => (CardRank.Two, CardSuit.Club),
            Card.TwoOfDiamonds => (CardRank.Two, CardSuit.Diamond),
            Card.TwoOfHearts => (CardRank.Two, CardSuit.Spade),
            Card.TwoOfSpades => (CardRank.Two, CardSuit.Heart),

            Card.ThreeOfClubs => (CardRank.Three, CardSuit.Club),
            Card.ThreeOfDiamonds => (CardRank.Three, CardSuit.Diamond),
            Card.ThreeOfHearts => (CardRank.Three, CardSuit.Heart),
            Card.ThreeOfSpades => (CardRank.Three, CardSuit.Spade),

            Card.FourOfClubs => (CardRank.Four, CardSuit.Club),
            Card.FourOfDiamonds => (CardRank.Four, CardSuit.Diamond),
            Card.FourOfHearts => (CardRank.Four, CardSuit.Heart),
            Card.FourOfSpades => (CardRank.Four, CardSuit.Spade),

            Card.FiveOfClubs => (CardRank.Five, CardSuit.Club),
            Card.FiveOfDiamonds => (CardRank.Five, CardSuit.Diamond),
            Card.FiveOfHearts => (CardRank.Five, CardSuit.Heart),
            Card.FiveOfSpades => (CardRank.Five, CardSuit.Spade),

            Card.SixOfClubs => (CardRank.Six, CardSuit.Club),
            Card.SixOfDiamonds => (CardRank.Six, CardSuit.Diamond),
            Card.SixOfHearts => (CardRank.Six, CardSuit.Heart),
            Card.SixOfSpades => (CardRank.Six, CardSuit.Spade),

            Card.SevenOfClubs => (CardRank.Seven, CardSuit.Club),
            Card.SevenOfDiamonds => (CardRank.Seven, CardSuit.Diamond),
            Card.SevenOfHearts => (CardRank.Seven, CardSuit.Heart),
            Card.SevenOfSpades => (CardRank.Seven, CardSuit.Spade),

            Card.EightOfClubs => (CardRank.Eight, CardSuit.Club),
            Card.EightOfDiamonds => (CardRank.Eight, CardSuit.Diamond),
            Card.EightOfHearts => (CardRank.Eight, CardSuit.Heart),
            Card.EightOfSpades => (CardRank.Eight, CardSuit.Spade),

            Card.NineOfClubs => (CardRank.Nine, CardSuit.Club),
            Card.NineOfDiamonds => (CardRank.Nine, CardSuit.Diamond),
            Card.NineOfHearts => (CardRank.Nine, CardSuit.Heart),
            Card.NineOfSpades => (CardRank.Nine, CardSuit.Spade),

            Card.TenOfClubs => (CardRank.Ten, CardSuit.Club),
            Card.TenOfDiamonds => (CardRank.Ten, CardSuit.Diamond),
            Card.TenOfHearts => (CardRank.Ten, CardSuit.Heart),
            Card.TenOfSpades => (CardRank.Ten, CardSuit.Spade),

            Card.JackOfClubs => (CardRank.Jack, CardSuit.Club),
            Card.JackOfDiamonds => (CardRank.Jack, CardSuit.Diamond),
            Card.JackOfHearts => (CardRank.Jack, CardSuit.Heart),
            Card.JackOfSpades => (CardRank.Jack, CardSuit.Spade),

            Card.QueenOfClubs => (CardRank.Queen, CardSuit.Club),
            Card.QueenOfDiamonds => (CardRank.Queen, CardSuit.Diamond),
            Card.QueenOfHearts => (CardRank.Queen, CardSuit.Heart),
            Card.QueenOfSpades => (CardRank.Queen, CardSuit.Spade),

            Card.KingOfClubs => (CardRank.King, CardSuit.Club),
            Card.KingOfDiamonds => (CardRank.King, CardSuit.Diamond),
            Card.KingOfHearts => (CardRank.King, CardSuit.Heart),
            Card.KingOfSpades => (CardRank.King, CardSuit.Spade),

            Card.AceOfClubs => (CardRank.Ace, CardSuit.Club),
            Card.AceOfDiamonds => (CardRank.Ace, CardSuit.Diamond),
            Card.AceOfHearts => (CardRank.Ace, CardSuit.Heart),
            Card.AceOfSpades => (CardRank.Ace, CardSuit.Spade),
            _ => throw new NotSupportedException()
        };
    }

    public static Card ToCard(CardRank cardRank, CardSuit suit)
    {
        return (cardRank, suit) switch
        {
            (CardRank.Two, CardSuit.Club) => Card.TwoOfClubs,
            (CardRank.Two, CardSuit.Diamond) => Card.TwoOfDiamonds,
            (CardRank.Two, CardSuit.Spade) => Card.TwoOfHearts,
            (CardRank.Two, CardSuit.Heart) => Card.TwoOfSpades,
            (CardRank.Three, CardSuit.Club) => Card.ThreeOfClubs,
            (CardRank.Three, CardSuit.Diamond) => Card.ThreeOfDiamonds,
            (CardRank.Three, CardSuit.Heart) => Card.ThreeOfHearts,
            (CardRank.Three, CardSuit.Spade) => Card.ThreeOfSpades,
            (CardRank.Four, CardSuit.Club) => Card.FourOfClubs,
            (CardRank.Four, CardSuit.Diamond) => Card.FourOfDiamonds,
            (CardRank.Four, CardSuit.Heart) => Card.FourOfHearts,
            (CardRank.Four, CardSuit.Spade) => Card.FourOfSpades,
            (CardRank.Five, CardSuit.Club) => Card.FiveOfClubs,
            (CardRank.Five, CardSuit.Diamond) => Card.FiveOfDiamonds,
            (CardRank.Five, CardSuit.Heart) => Card.FiveOfHearts,
            (CardRank.Five, CardSuit.Spade) => Card.FiveOfSpades,
            (CardRank.Six, CardSuit.Club) => Card.SixOfClubs,
            (CardRank.Six, CardSuit.Diamond) => Card.SixOfDiamonds,
            (CardRank.Six, CardSuit.Heart) => Card.SixOfHearts,
            (CardRank.Six, CardSuit.Spade) => Card.SixOfSpades,
            (CardRank.Seven, CardSuit.Club) => Card.SevenOfClubs,
            (CardRank.Seven, CardSuit.Diamond) => Card.SevenOfDiamonds,
            (CardRank.Seven, CardSuit.Heart) => Card.SevenOfHearts,
            (CardRank.Seven, CardSuit.Spade) => Card.SevenOfSpades,
            (CardRank.Eight, CardSuit.Club) => Card.EightOfClubs,
            (CardRank.Eight, CardSuit.Diamond) => Card.EightOfDiamonds,
            (CardRank.Eight, CardSuit.Heart) => Card.EightOfHearts,
            (CardRank.Eight, CardSuit.Spade) => Card.EightOfSpades,
            (CardRank.Nine, CardSuit.Club) => Card.NineOfClubs,
            (CardRank.Nine, CardSuit.Diamond) => Card.NineOfDiamonds,
            (CardRank.Nine, CardSuit.Heart) => Card.NineOfHearts,
            (CardRank.Nine, CardSuit.Spade) => Card.NineOfSpades,
            (CardRank.Ten, CardSuit.Club) => Card.TenOfClubs,
            (CardRank.Ten, CardSuit.Diamond) => Card.TenOfDiamonds,
            (CardRank.Ten, CardSuit.Heart) => Card.TenOfHearts,
            (CardRank.Ten, CardSuit.Spade) => Card.TenOfSpades,
            (CardRank.Jack, CardSuit.Club) => Card.JackOfClubs,
            (CardRank.Jack, CardSuit.Diamond) => Card.JackOfDiamonds,
            (CardRank.Jack, CardSuit.Heart) => Card.JackOfHearts,
            (CardRank.Jack, CardSuit.Spade) => Card.JackOfSpades,
            (CardRank.Queen, CardSuit.Club) => Card.QueenOfClubs,
            (CardRank.Queen, CardSuit.Diamond) => Card.QueenOfDiamonds,
            (CardRank.Queen, CardSuit.Heart) => Card.QueenOfHearts,
            (CardRank.Queen, CardSuit.Spade) => Card.QueenOfSpades,
            (CardRank.King, CardSuit.Club) => Card.KingOfClubs,
            (CardRank.King, CardSuit.Diamond) => Card.KingOfDiamonds,
            (CardRank.King, CardSuit.Heart) => Card.KingOfHearts,
            (CardRank.King, CardSuit.Spade) => Card.KingOfSpades,
            (CardRank.Ace, CardSuit.Club) => Card.AceOfClubs,
            (CardRank.Ace, CardSuit.Diamond) => Card.AceOfDiamonds,
            (CardRank.Ace, CardSuit.Heart) => Card.AceOfHearts,
            (CardRank.Ace, CardSuit.Spade) => Card.AceOfSpades,
            _ => throw new NotSupportedException()
        };
    }

    //public static int ToHandCard(byte binaryCard)
    //{
    //    return (Card)binaryCard switch
    //    {

    //    };
    //}
}
