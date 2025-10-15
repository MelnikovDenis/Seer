namespace Seer.App.Utils;

internal sealed class ShuffledNumberIterator
{
    private readonly int[] _numbers;

    private int _currentIndex = 0;

    public bool HasNext => _currentIndex < _numbers.Length;

    public ShuffledNumberIterator(int[] sourceNumbers, Random random)
    {
        _numbers = new int[sourceNumbers.Length];
        Array.Copy(sourceNumbers, _numbers, sourceNumbers.Length);

        // Fisher–Yates shuffle
        for (var i = _numbers.Length - 1; i > 0; i--)
        {
            var j = random.Next(i + 1);
            (_numbers[i], _numbers[j]) = (_numbers[j], _numbers[i]);
        }
    }

    public int Next()
    {
        if (!HasNext)
        {
            throw new InvalidOperationException("No more numbers available in the shuffled sequence.");
        }    

        return _numbers[_currentIndex++];
    }
}
