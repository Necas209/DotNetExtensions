using DotNetExtensions.Collections;

namespace DotNetExtensionsTests.Collections;

public partial class EnumerableExtensionsTests
{
    [Test]
    public async Task Pairs_SourceHasMultipleElements_ReturnsExpectedPairs()
    {
        await AssertPairsAreExpected(_defaultSource);
    }

    [Test]
    public async Task Pairs_SourceIsCollection_ReturnsExpectedPairs()
    {
        await AssertPairsAreExpected(_defaultSource.ToHashSet());
    }

    [Test]
    public async Task Pairs_SourceIsEnumerable_ReturnsExpectedPairs()
    {
        await AssertPairsAreExpected(Enumerable.Range(1, 5).Select(i => i));
    }

    private static async Task AssertPairsAreExpected(IEnumerable<int> source)
    {
        var result = source.Pairs().ToList();

        using var _ = Assert.Multiple();
        await Assert.That(result).Count().IsEqualTo(10);
        await Assert.That(result[0]).IsEqualTo((1, 2));
        await Assert.That(result[1]).IsEqualTo((1, 3));
        await Assert.That(result[2]).IsEqualTo((1, 4));
        await Assert.That(result[3]).IsEqualTo((1, 5));
        await Assert.That(result[4]).IsEqualTo((2, 3));
        await Assert.That(result[5]).IsEqualTo((2, 4));
        await Assert.That(result[6]).IsEqualTo((2, 5));
        await Assert.That(result[7]).IsEqualTo((3, 4));
        await Assert.That(result[8]).IsEqualTo((3, 5));
        await Assert.That(result[9]).IsEqualTo((4, 5));
    }
}