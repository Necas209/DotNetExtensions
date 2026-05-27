using DotNetExtensions.Collections;

namespace DotNetExtensionsTests.Collections;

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
    public void Product_SourceIsEmpty_ThrowsInvalidOperationException()
    {
        int[] source = [];
        Assert.ThrowsExactly<InvalidOperationException>(() => source.Product());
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
    public void And_SourceIsEmpty_ThrowsInvalidOperationException()
    {
        int[] source = [];
        Assert.ThrowsExactly<InvalidOperationException>(() => source.And());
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
    public void Or_SourceIsEmpty_ThrowsInvalidOperationException()
    {
        int[] source = [];
        Assert.ThrowsExactly<InvalidOperationException>(() => source.Or());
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
    public void Xor_SourceIsEmpty_ThrowsInvalidOperationException()
    {
        int[] source = [];
        Assert.ThrowsExactly<InvalidOperationException>(() => source.Xor());
    }
}