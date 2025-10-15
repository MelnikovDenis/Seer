namespace Seer.App.Models;

public sealed record class CactpotStatisticObject
{    
    public CactpotStatisticItem[] RowStatistics { get; }

    public CactpotStatisticItem[] ColumnStatistics { get; }

    public CactpotStatisticItem MainDiagonalStatistic { get; set; }

    public CactpotStatisticItem SecondaryDiagonalStatistic { get; set; }

    public CactpotStatisticObject(int dimensionLength) 
    {
        RowStatistics = new CactpotStatisticItem[dimensionLength];

        ColumnStatistics = new CactpotStatisticItem[dimensionLength];

        MainDiagonalStatistic = new CactpotStatisticItem();

        SecondaryDiagonalStatistic = new CactpotStatisticItem();
    }
}
