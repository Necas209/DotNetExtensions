using DotNetExtensions.Collections;

namespace DotNetExtensions.Tests.Collections;

public partial class EnumerableExtensionsTests
{
    [Test]
    public async Task SkipAt_ValidIndex_RemovesElementAtIndex()
    {
        var result = _defaultSource.SkipAt(4);
        await Assert.That(result).IsEquivalentTo([1, 2, 3, 4]);
    }

    [Test]
    public async Task SkipAt_IndexOutOfRange_ThrowsArgumentOutOfRangeException()
    {
        using var _ = Assert.Multiple();
        await Assert.That(() => _defaultSource.SkipAt(5)).ThrowsExactly<ArgumentOutOfRangeException>();
        await Assert.That(() => YieldSource().SkipAt(5).ToList()).ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task SkipAt_NegativeIndex_ThrowsArgumentOutOfRangeException()
    {
        await Assert.That(() => _defaultSource.SkipAt(-1)).ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task SkipAt_EmptySource_ThrowsArgumentOutOfRangeException()
    {
        int[] source = [];
        await Assert.That(() => source.SkipAt(0)).ThrowsExactly<ArgumentOutOfRangeException>();
    }

    [Test]
    public async Task SkipAtOrDefault_ValidIndex_RemovesElementAtIndex()
    {
        var result = _defaultSource.SkipAtOrDefault(2);
        await Assert.That(result).IsEquivalentTo([1, 2, 4, 5]);
    }

    [Test]
    public async Task SkipAtOrDefault_NegativeIndex_ReturnsOriginalSequence()
    {
        var result = _defaultSource.SkipAtOrDefault(-1);
        await Assert.That(result).IsSameReferenceAs(_defaultSource);
    }

    [Test]
    public async Task SkipAtOrDefault_IndexOutOfRange_ReturnsOriginalSequence()
    {
        using var _ = Assert.Multiple();
        await Assert.That(_defaultSource.SkipAtOrDefault(5)).IsSameReferenceAs(_defaultSource);
        await Assert.That(YieldSource().SkipAtOrDefault(5)).IsEquivalentTo(YieldSource());
    }

    [Test]
    public async Task SkipAtOrDefault_EmptySource_ReturnsEmpty()
    {
        int[] source = [];
        var result = source.SkipAtOrDefault(0);
        await Assert.That(result).IsEmpty();
    }
}