namespace Seer.App.Models;

public class CactpotMatrix : CactpotBase
{
    private static readonly IReadOnlyDictionary<int, int> SumRewardPairs = new Dictionary<int, int>()
    {
        { 6, 10000 },
        { 7, 36 },
        { 8, 720 },
        { 9, 360 },
        { 10, 80 },
        { 11, 252 },
        { 12, 108 },
        { 13, 72 },
        { 14, 54 },
        { 15, 180 },
        { 16, 72 },
        { 17, 180 },
        { 18, 119 },
        { 19, 36 },
        { 20, 306 },
        { 21, 1080 },
        { 22, 144 },
        { 23, 1800 },
        { 24, 3600 }
    };

    private readonly int[,] _matrix;

    public CactpotMatrix(int[,] matrix)
    {
        ValidateMatrix(matrix);

        _matrix = matrix;
    }

    public int GetRewardByRow(int rowIndex)
    {
        if (rowIndex < 0 || rowIndex >= DIMENSION_LENGTH)
        {
            throw new ArgumentOutOfRangeException(nameof(rowIndex), $"Row index must be between 0 and {DIMENSION_LENGTH - 1}.");
        }

        var sum = 0;

        for (var i = 0; i < DIMENSION_LENGTH; ++i)
        {
            sum += _matrix[rowIndex, i];
        }

        return SumRewardPairs[sum];
    }

    public int GetRewardByColumn(int columnIndex)
    {
        if (columnIndex < 0 || columnIndex >= DIMENSION_LENGTH)
        {
            throw new ArgumentOutOfRangeException(nameof(columnIndex), $"Column index must be between 0 and {DIMENSION_LENGTH - 1}.");
        }

        var sum = 0;

        for (var i = 0; i < DIMENSION_LENGTH; ++i)
        {
            sum += _matrix[i, columnIndex];
        }

        return SumRewardPairs[sum];
    }

    public int GetRewardByMainDiagonal()
    {
        var sum = 0;

        for (var i = 0; i < DIMENSION_LENGTH; ++i) 
        {
            sum += _matrix[i, i];
        }

        return SumRewardPairs[sum];
    }

    public int GetRewardBySecondaryDiagonal()
    {
        var sum = 0;

        for (var i = 0; i < DIMENSION_LENGTH; ++i)
        {
            sum += _matrix[i, DIMENSION_LENGTH - i - 1];
        }

        return SumRewardPairs[sum];
    }

    private static void ValidateMatrix(int[,] matrix)
    {
        if (matrix.GetLength(0) != DIMENSION_LENGTH)
        {
            throw new ArgumentException($"Matrix array dimension 0 must be {DIMENSION_LENGTH}.", nameof(matrix));
        }

        if (matrix.GetLength(1) != DIMENSION_LENGTH) 
        {
            throw new ArgumentException($"Matrix array dimension 1 must be {DIMENSION_LENGTH}.", nameof(matrix));
        }

        var matrixValues = new HashSet<int>(DIMENSION_LENGTH * DIMENSION_LENGTH);

        for (var i = 0; i < DIMENSION_LENGTH; ++i)
        {
            for (var j = 0; j < DIMENSION_LENGTH; ++j)
            {
                var curValue = matrix[i, j];

                if (!AllValues.Contains(curValue))
                {
                    throw new ArgumentException($"Matrix array contains an invalid value: {curValue}.", nameof(matrix));
                }

                if (matrixValues.Contains(curValue))
                {
                    throw new ArgumentException($"Matrix array contains a duplicate value: {curValue}.", nameof(matrix));
                }

                matrixValues.Add(curValue);
            }
        }
    }
}
