using Seer.App.Models;

namespace Seer.Console.Utils;

public static class StringUtils
{
    public static int[,] ParseTwoDimensionalIntArray(string input, int dimension0Length, int dimension1Length)
    {
        var strNumbers = input.Split(' ');

        if(strNumbers.Length != dimension0Length * dimension1Length)
        {
            throw new ArgumentException($"Input string must contain exactly {dimension0Length * dimension1Length} numbers.", nameof(input));
        }

        var numbers = new int[dimension0Length, dimension1Length];

        for (var i = 0; i < dimension0Length; ++i)
        {
            for (var j = 0; j < dimension1Length; ++j) 
            {
                numbers[i, j] = int.Parse(strNumbers[i * dimension1Length + j]);
            }
        }

        return numbers;
    }

    public static string GetBestChoiceToCactpotFromStatisticObject(CactpotStatisticObject statisticObject)
    {
        var maxColumnAverageReward = statisticObject.ColumnStatistics.MaxBy(item => item.AverageReward);
        var maxColumnAverageRewardIndex = Array.IndexOf(statisticObject.ColumnStatistics, maxColumnAverageReward);

        var maxRowAverageReward = statisticObject.RowStatistics.MaxBy(item => item.AverageReward);
        var maxRowAverageRewardIndex = Array.IndexOf(statisticObject.RowStatistics, maxRowAverageReward);

        var maxAverageReward = Math.Max(maxColumnAverageReward.AverageReward, maxRowAverageReward.AverageReward);
        maxAverageReward = Math.Max(maxAverageReward, statisticObject.MainDiagonalStatistic.AverageReward);
        maxAverageReward = Math.Max(maxAverageReward, statisticObject.SecondaryDiagonalStatistic.AverageReward);

        if (maxAverageReward == maxColumnAverageReward.AverageReward)
        {
            return $"Your best choice is column {maxColumnAverageRewardIndex + 1}, your average reward is {maxColumnAverageReward.AverageReward}";
        }
        else if (maxAverageReward == maxRowAverageReward.AverageReward)
        {
            return $"Your best choice is row {maxRowAverageRewardIndex + 1}, your average reward is {maxRowAverageReward.AverageReward}";
        }
        else if (maxAverageReward == statisticObject.MainDiagonalStatistic.AverageReward)
        {
            return $"Your best choice is main diagonal, your average reward is {statisticObject.MainDiagonalStatistic.AverageReward}";
        }
        else
        {
            return $"Your best choice is secondary diagonal, your average reward is {statisticObject.SecondaryDiagonalStatistic.AverageReward}";
        }
    }
}
