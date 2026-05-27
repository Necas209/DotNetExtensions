using DotNetExtensions.Core;

namespace DotNetExtensionsTests.Core;

public class NumberExtensionsTests
{
    [Test]
    [Arguments(0, 1)]
    [Arguments(1, 1)]
    [Arguments(10, 2)]
    [Arguments(-1, 1)]
    [Arguments(-10, 2)]
    [Arguments(-100, 3)]
    [Arguments(int.MaxValue, 10)]
    [Arguments(int.MinValue, 10)]
    public async Task NumberOfDigits_VariousInputs_ReturnsExpected(int value, int expected)
    {
        await Assert.That(value.NumberOfDigits()).IsEqualTo(expected);
    }

    [Test]
    [Arguments(0, 0, 0)]
    [Arguments(1, 0, 1)]
    [Arguments(10, 1, 0)]
    [Arguments(1234, 12, 34)]
    [Arguments(123456, 123, 456)]
    [Arguments(1234567, 123, 4567)]
    public async Task Split_VariousInputs_ReturnsExpected(int value, int expectedLeft, int expectedRight)
    {
        await Assert.That(value.Split()).IsEqualTo((expectedLeft, expectedRight));
    }

    [Test]
    public void Split_NegativeNumber_ThrowsArgumentOutOfRangeException()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => (-123).Split());
    }

    [Test]
    [Arguments(0, true)]
    [Arguments(1, true)]
    [Arguments(11, true)]
    [Arguments(121, true)]
    [Arguments(12321, true)]
    [Arguments(1234321, true)]
    [Arguments(12, false)]
    [Arguments(123, false)]
    [Arguments(1234, false)]
    [Arguments(int.MaxValue, false)]
    [Arguments(int.MinValue, false)]
    public async Task IsPalindrome_VariousInputs_ReturnsExpected(int value, bool expected)
    {
        await Assert.That(value.IsPalindrome()).IsEqualTo(expected);
    }

    [Test
    ]
    [Arguments(0, 0)]
    [Arguments(1, 1)]
    [Arguments(10, 1)]
    [Arguments(12, 21)]
    [Arguments(1234, 4321)]
    [Arguments(1234567, 7654321)]
    [Arguments(-1, -1)]
    [Arguments(-10, -1)]
    [Arguments(-12, -21)]
    [Arguments(-1234, -4321)]
    [Arguments(-1234567, -7654321)]
    public async Task Reverse_VariousInputs_ReturnsExpected(int value, int expected)
    {
        await Assert.That(value.Reverse()).IsEqualTo(expected);
    }

    [Test]
    public void Reverse_IntMaxValue_ThrowsOverflowException()
    {
        Assert.ThrowsExactly<OverflowException>(() => int.MaxValue.Reverse());
    }
}