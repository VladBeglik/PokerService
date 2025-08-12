using System.Security.Cryptography;

namespace Poker.App.Infrastructure;

public static class RangesGenerator
{
    /// <summary>
    /// Сгенерерировать псевдослучайные числа
    /// </summary>
    /// <param name="totalRolls">количество чисел</param>
    /// <param name="maxValue">максимальное значение</param>
    /// <param name="exclusiveBytes"></param>
    /// <returns></returns>
    public static byte[] Generate(int totalRolls, byte maxValue, HashSet<byte> exclusiveBytes)
    {
        using var rngCsp = RandomNumberGenerator.Create();

        var results = new byte[totalRolls];

        for (var i = 0; i < totalRolls; i++)
        {
            do
            {
                do
                {
                    rngCsp.GetBytes(results, i, 1);
                }
                while (!IsFairRoll(results[i], maxValue));
                results[i] = (byte)((results[i] % maxValue) + 1);
            }
            while (exclusiveBytes.Contains(results[i]));
            exclusiveBytes.Add(results[i]);
        }

        return results;
    }

    /// <summary>
    /// Сгенерерировать псевдослучайные числа
    /// </summary>
    /// <param name="totalRolls">количество чисел</param>
    /// <param name="maxValue">максимальное значение</param>
    /// <returns></returns>
    public static byte[] Generate(int totalRolls, byte maxValue)
    {
        using var rngCsp = RandomNumberGenerator.Create();

        var exclusiveBytes = new HashSet<byte>();

        var results = new byte[totalRolls];

        for (var i = 0; i < totalRolls; i++)
        {
            do
            {
                do
                {
                    rngCsp.GetBytes(results, i, 1);
                }
                while (!IsFairRoll(results[i], maxValue));
                results[i] = (byte)((results[i] % maxValue) + 1);
            }
            while (exclusiveBytes.Contains(results[i]));
            exclusiveBytes.Add(results[i]);
        }

        return results;
    }

    private static bool IsFairRoll(byte roll, byte maxValue)
    {
        int fullSetsOfValues = byte.MaxValue / maxValue;

        return roll < maxValue * fullSetsOfValues;
    }

}
