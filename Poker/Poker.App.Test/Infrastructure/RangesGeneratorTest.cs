using Poker.App.Infrastructure;

namespace Poker.App.Test.Infrastructure;

public class RangesGeneratorTest
{
    [Fact]
    public void Generate_With10kHandsFor5users_ShouldCorrectBlind()
    {
        var dictionary = Enumerable.Range(1, 52).ToDictionary(k => k, v => 0);

        for (var i = 0; i < 10_000; i++)
        {
            var cards = new HashSet<byte>();

            for (var j = 0; j < 5; j++)
                cards.AddRange(RangesGenerator.Generate(2, 52, cards));

            cards.AddRange(RangesGenerator.Generate(3, 52, cards));
            cards.AddRange(RangesGenerator.Generate(1, 52, cards));
            cards.AddRange(RangesGenerator.Generate(1, 52, cards));

            if (cards.Count != 15)
                throw new Exception();

            foreach (var card in cards)
                dictionary[card]++;
        }
        var totalCards = dictionary.Values.Sum();
        var average = totalCards / dictionary.Count;
        var min = dictionary.Values.Min();
        var max = dictionary.Values.Max();

        var variationMin = (double)(average - min) / average * 100;
        var variationMax = (double)(max - average) / average * 100;

        var variation = variationMin > variationMax ? variationMin : variationMax;

        Assert.True(variation < 5);
    }

    [Fact]
    public void Generate_With100kHandsFor5users_ShouldCorrectBlind()
    {
        var dictionary = Enumerable.Range(1, 52).ToDictionary(k => k, v => 0);

        for (var i = 0; i < 100_000; i++)
        {
            var cards = new HashSet<byte>();

            for (var j = 0; j < 5; j++)
                cards.AddRange(RangesGenerator.Generate(2, 52, cards));

            cards.AddRange(RangesGenerator.Generate(3, 52, cards));
            cards.AddRange(RangesGenerator.Generate(1, 52, cards));
            cards.AddRange(RangesGenerator.Generate(1, 52, cards));

            if (cards.Count != 15)
                throw new Exception();

            foreach (var card in cards)
                dictionary[card]++;
        }
        var totalCards = dictionary.Values.Sum();
        var average = totalCards / dictionary.Count;
        var min = dictionary.Values.Min();
        var max = dictionary.Values.Max();

        var variationMin = (double)(average - min) / average * 100;
        var variationMax = (double)(max - average) / average * 100;

        var variation = variationMin > variationMax ? variationMin : variationMax;

        Assert.True(variation < 3);
    }
}
