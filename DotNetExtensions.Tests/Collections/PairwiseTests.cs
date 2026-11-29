using DotNetExtensions.Collections;

namespace DotNetExtensions.Tests.Collections;

public partial class EnumerableExtensionsTests
{
    [Test]
    public async Task Pairwise_SourceHasMultipleElements_ReturnsExpectedPairs()
    {
        var result = _defaultSource.Pairwise().ToList();

        using var _ = Assert.Multiple();
        await Assert.That(result).Count().IsEqualTo(4);
        await Assert.That(result[0]).IsEqualTo((1, 2));
        await Assert.That(result[1]).IsEqualTo((2, 3));
        await Assert.That(result[2]).IsEqualTo((3, 4));
        await Assert.That(result[3]).IsEqualTo((4, 5));
    }

    [Test]
    public async Task Pairwise_SourceHasOneElement_ReturnsEmpty()
    {
        int[] source = [1];
        var result = source.Pairwise();
        await Assert.That(result).IsEmpty();
    }

    [Test]
    public async Task Pairwise_SourceIsEmpty_ReturnsEmpty()
    {
        int[] source = [];
        var result = source.Pairwise();
        await Assert.That(result).IsEmpty();
    }
}