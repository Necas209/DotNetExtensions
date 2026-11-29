using System.Collections.Immutable;
using DotNetExtensions.Collections;

namespace DotNetExtensions.Tests.Collections;

public partial class EnumerableExtensionsTests
{
    [Test]
    public async Task Quintuples_SourceHasEnoughElements_ReturnsExpectedQuintuples()
    {
        int[] source = [1, 2, 3, 4, 5, 6, 7, 8, 9];
        var result = source.Quintuples().ToList();

        using var _ = Assert.Multiple();
        await Assert.That(result).Count().IsEqualTo(5);
        await Assert.That(result[0]).IsEqualTo((1, 2, 3, 4, 5));
        await Assert.That(result[1]).IsEqualTo((2, 3, 4, 5, 6));
        await Assert.That(result[2]).IsEqualTo((3, 4, 5, 6, 7));
        await Assert.That(result[3]).IsEqualTo((4, 5, 6, 7, 8));
        await Assert.That(result[4]).IsEqualTo((5, 6, 7, 8, 9));
    }

    [Test]
    [MethodDataSource(nameof(LessThanFiveElements))]
    public async Task Quintuples_SourceHasLessThanFiveElements_ReturnsEmpty(ImmutableArray<int> source)
    {
        var result = source.Quintuples();
        await Assert.That(result).IsEmpty();
    }

    public static IEnumerable<ImmutableArray<int>> LessThanFiveElements()
    {
        yield return [];
        yield return [1];
        yield return [1, 2];
        yield return [1, 2, 3];
        yield return [1, 2, 3, 4];
    }
}