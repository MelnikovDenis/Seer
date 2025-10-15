
using Seer.App.Models;
using Seer.App.Services.Options;

namespace Seer.App.Services;

public class Seer
{
    private readonly Random _random;

    private readonly SeerOptions _options;

    public CactpotStatisticObject Statistic { get; }

    public Seer(Random random, SeerOptions options) 
    {
        _random = random;
        _options = options;

        Statistic = new CactpotStatisticObject(CactpotBase.DIMENSION_LENGTH);
    }

    public void CollectStatistic(CactpotTemplate template)
    {
        for (var i = 0; i < _options.IterationsCount; ++i) 
        {
            CollectStatisticStep(template);
        }
    }

    public Task CollectStatisticAsync(CactpotTemplate template, CancellationToken cancellationToken = default)
    {
        return Task.Run(() => {

            for (var i = 0; i < _options.IterationsCount; ++i) 
            {
                cancellationToken.ThrowIfCancellationRequested();

                CollectStatisticStep(template);
            }
        }, cancellationToken);
    }

    private void CollectStatisticStep(CactpotTemplate template)
    {
        var matrix = template.GetRandomMatrixFromTemplate(_random);

        for (var i = 0; i < CactpotBase.DIMENSION_LENGTH; ++i) 
        {
            Statistic.RowStatistics[i] = Statistic.RowStatistics[i].AddReward(matrix.GetRewardByRow(i));
        }

        for (var i = 0; i < CactpotBase.DIMENSION_LENGTH; ++i) 
        {
            Statistic.ColumnStatistics[i] = Statistic.ColumnStatistics[i].AddReward(matrix.GetRewardByColumn(i));
        }

        Statistic.MainDiagonalStatistic = Statistic.MainDiagonalStatistic.AddReward(matrix.GetRewardByMainDiagonal());

        Statistic.SecondaryDiagonalStatistic = Statistic.SecondaryDiagonalStatistic.AddReward(matrix.GetRewardBySecondaryDiagonal());
    }
}
