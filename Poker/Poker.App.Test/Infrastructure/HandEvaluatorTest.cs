using Poker.App.Infrastructure;
using Poker.Domain.Enums;

namespace Poker.App.Test.Infrastructure;

public class HandEvaluatorTest
{
    [Fact]
    public void EvalSevenCard_WithDifferentHighCard_ShouldBeDifferentRating()
    {
        //Arrange
        var bord = new List<byte>
        {
            (byte)Card.QueenOfDiamonds,
            (byte)Card.NineOfDiamonds,
            (byte)Card.EightOfHearts,
            (byte)Card.SevenOfClubs,
            (byte)Card.TwoOfClubs,
        };

        var (firstCard, secondCard) = ((byte)Card.AceOfSpades, (byte)Card.KingOfSpades);
        var secondPlayerCards = (firstCard: (byte)Card.AceOfClubs, secondCard: (byte)Card.JackOfClubs);
        //Act
        var firstPlayerRating = HandEvaluator.EvalSevenCard(bord, firstCard, secondCard);
        var seconsPlayerRating = HandEvaluator.EvalSevenCard(bord, secondPlayerCards.firstCard, secondPlayerCards.secondCard);
        //Assert
        Assert.True(firstPlayerRating > 6185 && seconsPlayerRating > 6185, "There must be a high card");
        Assert.True(firstPlayerRating < seconsPlayerRating, "Еrror in determining the seniority of cards");
    }

    [Fact]
    public void EvalSevenCard_WithDifferentHighCard_ShouldBeDifferentRating2()
    {
        //Arrange
        var bord = new List<byte>
        {
            (byte)Card.FiveOfClubs,
            (byte)Card.ThreeOfHearts,
            (byte)Card.ThreeOfClubs,
            (byte)Card.NineOfSpades,
            (byte)Card.KingOfClubs,
        };


        var firstPlayerCards = (firstCard: (byte)Card.TwoOfSpades, secondCard: (byte)Card.FourOfDiamonds);
        var secondPlayerCards = (firstCard: (byte)Card.QueenOfDiamonds, secondCard: (byte)Card.FiveOfHearts);
        var thirdPlayerCards = (firstCard: (byte)Card.JackOfSpades, secondCard: (byte)Card.TenOfSpades);
        //Act
        var firstPlayerRating = HandEvaluator.EvalSevenCard(bord, firstPlayerCards.firstCard, firstPlayerCards.secondCard);
        var secondPlayerRating = HandEvaluator.EvalSevenCard(bord, secondPlayerCards.firstCard, secondPlayerCards.secondCard);
        var thirdPlayerRating = HandEvaluator.EvalSevenCard(bord, thirdPlayerCards.firstCard, thirdPlayerCards.secondCard);

        var firstPlayerRating2 = HandEvaluator.EvalSevenCard(bord, new byte[] { firstPlayerCards.firstCard, firstPlayerCards.secondCard });
        var secondPlayerRating2 = HandEvaluator.EvalSevenCard(bord, new byte[] { secondPlayerCards.firstCard, secondPlayerCards.secondCard });
        var thirdPlayerRating2 = HandEvaluator.EvalSevenCard(bord, new byte[] { thirdPlayerCards.firstCard, thirdPlayerCards.secondCard });
        //Assert
        Assert.Equal(firstPlayerRating, firstPlayerRating2);
        Assert.Equal(secondPlayerRating, secondPlayerRating2);
        Assert.Equal(thirdPlayerRating, thirdPlayerRating2);
    }
}
