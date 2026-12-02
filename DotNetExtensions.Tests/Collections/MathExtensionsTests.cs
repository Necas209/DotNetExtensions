using DotNetExtensions.Collections;

namespace DotNetExtensions.Tests.Collections;

public partial class EnumerableExtensionsTests
{
    [Test]
    public async Task Product_SourceHasMultipleElements_ReturnsCorrectProduct()
    {
        var result = _defaultSource.Product();
        await Assert.That(result).IsEqualTo(120);
    }

    [Test]
    public async Task Product_SourceHasOneElement_ReturnsThatElement()
    {
        int[] source = [7];
        var result = source.Product();
        await Assert.That(result).IsEqualTo(7);
    }

    [Test]
    public async Task Product_SourceIsEmpty_ThrowsInvalidOperationException()
    {
        using var _ = Assert.Multiple();
        await Assert.That(Array.Empty<int>().Product).ThrowsExactly<InvalidOperationException>();
        await Assert.That(YieldEmpty().Product).ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task Product_With_Selector_Returns_CorrectValue()
    {
        int[] source = [1, 2, 3, 4];
        var result = source.Product(x => x * 2);
        await Assert.That(result).IsEqualTo(384);
    }

    [Test]
    public async Task And_SourceHasMultipleElements_ReturnsCorrectAnd()
    {
        int[] source = [1, 3, 7, 15];
        var result = source.And();
        await Assert.That(result).IsEqualTo(1);
    }

    [Test]
    public async Task And_SourceHasOneElement_ReturnsThatElement()
    {
        int[] source = [7];
        var result = source.And();
        await Assert.That(result).IsEqualTo(7);
    }

    [Test]
    public async Task And_SourceIsEmpty_ThrowsInvalidOperationException()
    {
        await Assert.That(Array.Empty<int>().And).ThrowsExactly<InvalidOperationException>();
        await Assert.That(YieldEmpty().And).ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task Or_SourceHasMultipleElements_ReturnsCorrectOr()
    {
        var result = _defaultSource.Or();
        await Assert.That(result).IsEqualTo(7);
    }

    [Test]
    public async Task Or_SourceHasOneElement_ReturnsThatElement()
    {
        int[] source = [8];
        var result = source.Or();
        await Assert.That(result).IsEqualTo(8);
    }

    [Test]
    public async Task Or_SourceIsEmpty_ThrowsInvalidOperationException()
    {
        await Assert.That(Array.Empty<int>().Or).ThrowsExactly<InvalidOperationException>();
        await Assert.That(YieldEmpty().Or).ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task Xor_SourceHasMultipleElements_ReturnsCorrectXor()
    {
        var result = _defaultSource.Xor();
        await Assert.That(result).IsEqualTo(1);
    }

    [Test]
    public async Task Xor_SourceHasOneElement_ReturnsThatElement()
    {
        int[] source = [9];
        var result = source.Xor();
        await Assert.That(result).IsEqualTo(9);
    }

    [Test]
    public async Task Xor_SourceIsEmpty_ThrowsInvalidOperationException()
    {
        await Assert.That(Array.Empty<int>().Xor).ThrowsExactly<InvalidOperationException>();
        await Assert.That(YieldEmpty().Xor).ThrowsExactly<InvalidOperationException>();
    }
}