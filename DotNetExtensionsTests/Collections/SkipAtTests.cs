using DotNetExtensions.Collections;

namespace DotNetExtensionsTests.Collections;

public partial class EnumerableExtensionsTests
{
    [Test]
    public async Task SkipAt_ValidIndex_RemovesElementAtIndex()
    {
        var result = _defaultSource.SkipAt(4);
        await Assert.That(result).IsEquivalentTo([1, 2, 3, 4]);
    }

    [Test]
    public void SkipAt_IndexOutOfRange_ThrowsArgumentOutOfRangeException()
    {
        using var multiple = Assert.Multiple();
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = _defaultSource.SkipAt(5));
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = Numbers().SkipAt(5).ToList());
    }

    [Test]
    public void SkipAt_NegativeIndex_ThrowsArgumentOutOfRangeException()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _defaultSource.SkipAt(-1));
    }

    [Test]
    public void SkipAt_EmptySource_ThrowsArgumentOutOfRangeException()
    {
        int[] source = [];
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _ = source.SkipAt(0));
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
        var result = _defaultSource.SkipAtOrDefault(5);
        await Assert.That(result).IsSameReferenceAs(_defaultSource);
    }

    [Test]
    public async Task SkipAtOrDefault_EmptySource_ReturnsEmpty()
    {
        int[] source = [];
        var result = source.SkipAtOrDefault(0);
        await Assert.That(result).IsEmpty();
    }
}