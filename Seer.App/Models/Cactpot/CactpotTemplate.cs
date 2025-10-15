using Seer.App.Utils;

namespace Seer.App.Models;

public sealed class CactpotTemplate : CactpotBase
{
    private readonly int[,] _template;

    private readonly int[] _allowedValues;

    public CactpotTemplate(int[,] template) 
    {
        ValidateTemplate(template, out _allowedValues);

        _template = template;
    }

    public CactpotMatrix GetRandomMatrixFromTemplate(Random random)    
    {
        var shuffledNumberIterator = new ShuffledNumberIterator(_allowedValues, random);

        var matrix = new int[DIMENSION_LENGTH, DIMENSION_LENGTH];

        for(var i = 0; i < DIMENSION_LENGTH; ++i)
        {
            for(var j = 0; j < DIMENSION_LENGTH; ++j)
            {
                if (_template[i, j] == NO_VALUE)
                {
                    matrix[i, j] = shuffledNumberIterator.Next();
                }
                else
                {
                    matrix[i, j] = _template[i, j];
                }
            }
        }

        return new CactpotMatrix(matrix);
    }

    private static void ValidateTemplate(int[,] template, out int[] allowedValues)
    {
        if (template.GetLength(0) != DIMENSION_LENGTH)
        {
            throw new ArgumentException($"Template array dimension 0 must be {DIMENSION_LENGTH}.", nameof(template));
        }

        if (template.GetLength(1) != DIMENSION_LENGTH)
        {
            throw new ArgumentException($"Template array dimension 1 must be {DIMENSION_LENGTH}.", nameof(template));
        }

        var templateValues = new HashSet<int>(TEMPLATE_VALUES_COUNT);

        for (var i = 0; i < DIMENSION_LENGTH; ++i)
        {
            for (var j = 0; j < DIMENSION_LENGTH; ++j)
            {
                var curValue = template[i, j];

                if (curValue == NO_VALUE)
                {
                    continue;
                }

                if (!AllValues.Contains(curValue))
                {
                    throw new ArgumentException($"Template array contains an invalid value: {curValue}.", nameof(template));
                }

                if (templateValues.Contains(curValue))
                {
                    throw new ArgumentException($"Template array contains a duplicate value: {curValue}.", nameof(template));
                }

                templateValues.Add(curValue);
            }
        }

        allowedValues = AllValues.Except(templateValues).ToArray();
    }
}
