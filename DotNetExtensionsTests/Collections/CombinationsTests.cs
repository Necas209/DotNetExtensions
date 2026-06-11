using DotNetExtensions.Collections;

namespace DotNetExtensionsTests.Collections;

public partial class EnumerableExtensionsTests
{
    [Test]
    public async Task Combinations_LengthZero_ReturnsSingleEmptyCombination()
    {
        var result = _defaultSource.Combinations(0).ToList();

        using var _ = Assert.Multiple();
        await Assert.That(result).HasSingleItem();
        await Assert.That(result[0]).IsEmpty();
    }

    [Test]
    public async Task Combinations_LengthOne_ReturnsAllSingleElementCombinations()
    {
        const int length = 1;
        var result = _defaultSource.Combinations(length).ToList();

        using var _ = Assert.Multiple();
        await Assert.That(result).Count().IsEqualTo(_defaultSource.Length);

        foreach (var (i, item) in result.Index())
            await Assert.That(item).IsEquivalentTo(_defaultSource[i..(i + length)]);
    }

    [Test]
    public async Task Combinations_LengthTwo_ReturnsAllTwoElementCombinations()
    {
        var result = _defaultSource.Combinations(2).ToList();

        using var _ = Assert.Multiple();
        await Assert.That(result).Count().IsEqualTo(10);
        await Assert.That(result[0]).IsEquivalentTo([1, 2]);
        await Assert.That(result[1]).IsEquivalentTo([1, 3]);
        await Assert.That(result[2]).IsEquivalentTo([1, 4]);
        await Assert.That(result[3]).IsEquivalentTo([1, 5]);
        await Assert.That(result[4]).IsEquivalentTo([2, 3]);
        await Assert.That(result[5]).IsEquivalentTo([2, 4]);
        await Assert.That(result[6]).IsEquivalentTo([2, 5]);
        await Assert.That(result[7]).IsEquivalentTo([3, 4]);
        await Assert.That(result[8]).IsEquivalentTo([3, 5]);
        await Assert.That(result[9]).IsEquivalentTo([4, 5]);
    }

    [Test]
    public async Task Combinations_LengthThree_ReturnsAllThreeElementCombinations()
    {
        var result = _defaultSource.Combinations(3).ToList();

        using var _ = Assert.Multiple();
        await Assert.That(result).Count().IsEqualTo(10);
        await Assert.That(result[0]).IsEquivalentTo([1, 2, 3]);
        await Assert.That(result[1]).IsEquivalentTo([1, 2, 4]);
        await Assert.That(result[2]).IsEquivalentTo([1, 2, 5]);
        await Assert.That(result[3]).IsEquivalentTo([1, 3, 4]);
        await Assert.That(result[4]).IsEquivalentTo([1, 3, 5]);
        await Assert.That(result[5]).IsEquivalentTo([1, 4, 5]);
        await Assert.That(result[6]).IsEquivalentTo([2, 3, 4]);
        await Assert.That(result[7]).IsEquivalentTo([2, 3, 5]);
        await Assert.That(result[8]).IsEquivalentTo([2, 4, 5]);
        await Assert.That(result[9]).IsEquivalentTo([3, 4, 5]);
    }

    [Test]
    public async Task Combinations_LengthEqualsSource_ReturnsWholeSourceAsCombination()
    {
        var result = _defaultSource.Combinations(_defaultSource.Length).ToList();
        await Assert.That(result).HasSingleItem();
        await Assert.That(result[0]).IsEquivalentTo(_defaultSource);
    }

    [Test]
    public async Task Combinations_LengthGreaterThanSource_ReturnsEmpty()
    {
        using var _ = Assert.Multiple();
        await Assert.That(_defaultSource.Combinations(6)).IsEmpty();
        await Assert.That(YieldDefaultSource().Combinations(6)).IsEmpty();
    }

    [Test]
    public async Task Combinations_NegativeLength_ThrowsArgumentOutOfRangeException()
    {
        await Assert.That(() => _defaultSource.Combinations(-1)).ThrowsExactly<ArgumentOutOfRangeException>();
    }
}