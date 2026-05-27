namespace DotNetExtensionsTests.Collections;

public partial class EnumerableExtensionsTests
{
    private static int[] _defaultSource = null!;

    [Before(Class)]
    public static void Setup() => _defaultSource = [1, 2, 3, 4, 5];
}