namespace Seer.App.Models;

public abstract class CactpotBase
{
    public const int NO_VALUE = 0;

    public const int DIMENSION_LENGTH = 3;

    public const int TEMPLATE_VALUES_COUNT = 4;

    public static readonly IReadOnlySet<int> AllValues = new HashSet<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };    
}
