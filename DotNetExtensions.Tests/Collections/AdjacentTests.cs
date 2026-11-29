using DotNetExtensions.Collections;

namespace DotNetExtensions.Tests.Collections;

public partial class EnumerableExtensionsTests
{
    [Test]
    [Arguments(3, 3)]
    [Arguments(4, 2)]
    [Arguments(5, 1)]
    public async Task Adjacent_ValidLength_ReturnsSlidingWindows(int length, int expectedCount)
    {
        var result = _defaultSource.Adjacent(length).ToList();

        using var _ = Assert.Multiple();
        await Assert.That(result).Count().IsEqualTo(expectedCount);
        foreach (var (i, item) in result.Index())
            await Assert.That(item).IsEquivalentTo(_defaultSource[i..(i + length)]);
    }

    [Test]
    public async Task Adjacent_LengthGreaterThanSource_ReturnsEmpty()
    {
        var result = _defaultSource.Adjacent(6);
        await Assert.That(result).IsEmpty();
    }

    [Test]
    public async Task Adjacent_LengthZero_ReturnsEmpty()
    {
        var result = _defaultSource.Adjacent(0);
        await Assert.That(result).IsEmpty();
    }

    [Test]
    public async Task Adjacent_LengthEqualsSource_ReturnsWholeSourceAsWindow()
    {
        var result = _defaultSource.Adjacent(_defaultSource.Length);
        await Assert.That(result).IsEquivalentTo([_defaultSource]);
    }

    [Test]
    public async Task Adjacent_LengthNegative_ThrowsArgumentOutOfRangeException()
    {
        await Assert.That(() => _defaultSource.Adjacent(-1)).ThrowsExactly<ArgumentOutOfRangeException>();
    }
}