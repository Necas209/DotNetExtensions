namespace DotNetExtensionsTests.Collections;

public partial class EnumerableExtensionsTests
{
    private static int[] _defaultSource = null!;

    [Before(Class)]
    public static void Setup() => _defaultSource = [1, 2, 3, 4, 5];
    
    private static IEnumerable<int> Numbers()
    {
        yield return 1;
        yield return 2;
        yield return 3;
        yield return 4;
        yield return 5;
    }
}