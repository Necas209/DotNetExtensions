using DotNetExtensions.Utilities;

namespace DotNetExtensions.Tests.Utilities;

public class AccumulatorTests
{
    [Test]
    public async Task Add_WithSingleValue_UpdatesPropertiesCorrectly()
    {
        const int value = 5;
        var accumulator = new Accumulator<int>();
        accumulator.Add(value);

        using var _ = Assert.Multiple();
        await Assert.That(accumulator.Min).IsEqualTo(value);
        await Assert.That(accumulator.Max).IsEqualTo(value);
        await Assert.That(accumulator.Count).IsEqualTo(1);
        await Assert.That(accumulator.Sum).IsEqualTo(value);
        await Assert.That(accumulator.Mean).IsEqualTo(value);
    }

    [Test]
    public async Task Add_WithMultipleValues_UpdatesPropertiesCorrectly()
    {
        var accumulator = new Accumulator<int>();
        accumulator.Add(5);
        accumulator.Add(10);
        accumulator.Add(3);

        using var _ = Assert.Multiple();
        await Assert.That(accumulator.Min).IsEqualTo(3);
        await Assert.That(accumulator.Max).IsEqualTo(10);
        await Assert.That(accumulator.Count).IsEqualTo(3);
        await Assert.That(accumulator.Sum).IsEqualTo(18);
        await Assert.That(accumulator.Mean).IsEqualTo(6);
    }

    [Test]
    public async Task Reset_AfterAddingValues_ResetsProperties()
    {
        var accumulator = new Accumulator<int>();
        accumulator.Add(5);
        accumulator.Add(10);
        accumulator.Reset();

        using var multiple = Assert.Multiple();
        await Assert.That(accumulator.Min).IsEqualTo(int.MaxValue);
        await Assert.That(accumulator.Max).IsEqualTo(int.MinValue);
        await Assert.That(accumulator.Count).IsZero();
        await Assert.That(accumulator.Sum).IsZero();
        await Assert.That(() => accumulator.Mean).ThrowsExactly<InvalidOperationException>();
    }

    [Test]
    public async Task Add_WhenSumOverflows_ThrowsOverflowException()
    {
        var accumulator = new Accumulator<int>();
        accumulator.Add(int.MaxValue);
        await Assert.That(() => accumulator.Add(1)).ThrowsExactly<OverflowException>();
    }
}