namespace DotNetExtensions.Tests.Collections;

public partial class EnumerableExtensionsTests
{
    private static int[] _defaultSource = null!;

    [Before(Class)]
    public static void Setup() => _defaultSource = [1, 2, 3, 4, 5];

    private static IEnumerable<int> YieldSource()
    {
        yield return _defaultSource[0];
        yield return _defaultSource[1];
        yield return _defaultSource[2];
        yield return _defaultSource[3];
        yield return _defaultSource[4];
    }

    private static IEnumerable<int> YieldEmpty()
    {
        yield break;
    }
}