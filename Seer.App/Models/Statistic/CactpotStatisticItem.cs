namespace Seer.App.Models;

public record struct CactpotStatisticItem
{    
    public long RewardSum { get; private set; } = 0L;

    public long Count { get; private set; } = 0L;

    public long AverageReward => Count != 0L ? RewardSum / Count : 0L;

    public CactpotStatisticItem() { }

    public CactpotStatisticItem(long rewardSum, long count)
    {
        RewardSum = rewardSum;
        Count = count;
    }

    public CactpotStatisticItem AddReward(int reward)
    {
        return new CactpotStatisticItem(RewardSum + reward, Count + 1L);
    }
}
