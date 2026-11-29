using DotNetExtensions.Core;

namespace DotNetExtensions.Tests.Core;

public class EnumExtensionsTests
{
    [Flags]
    private enum ByteFlags : byte
    {
        Flag1 = 1 << 0,
        Flag2 = 1 << 1,
        Flag3 = 1 << 2,
        Flag4 = 1 << 3
    }

    [Test]
    public async Task HasAnyFlag_WithByteFlags_ReturnsExpectedResults()
    {
        const ByteFlags flags = ByteFlags.Flag1 | ByteFlags.Flag2 | ByteFlags.Flag4;

        using var _ = Assert.Multiple();
        await Assert.That(flags.HasAnyFlag(ByteFlags.Flag1)).IsTrue();
        await Assert.That(flags.HasAnyFlag(ByteFlags.Flag2)).IsTrue();
        await Assert.That(flags.HasAnyFlag(ByteFlags.Flag3)).IsFalse();
        await Assert.That(flags.HasAnyFlag(ByteFlags.Flag4)).IsTrue();
    }

    [Flags]
    private enum UShortFlags : ushort
    {
        Flag1 = 1 << 0,
        Flag2 = 1 << 1,
        Flag3 = 1 << 2,
        Flag4 = 1 << 3
    }

    [Test]
    public async Task HasAnyFlag_WithUShortFlags_ReturnsExpectedResults()
    {
        const UShortFlags flags = UShortFlags.Flag1 | UShortFlags.Flag2 | UShortFlags.Flag4;

        using var _ = Assert.Multiple();
        await Assert.That(flags.HasAnyFlag(UShortFlags.Flag1)).IsTrue();
        await Assert.That(flags.HasAnyFlag(UShortFlags.Flag2)).IsTrue();
        await Assert.That(flags.HasAnyFlag(UShortFlags.Flag3)).IsFalse();
        await Assert.That(flags.HasAnyFlag(UShortFlags.Flag4)).IsTrue();
    }

    [Flags]
    private enum UIntFlags : uint
    {
        Flag1 = 1 << 0,
        Flag2 = 1 << 1,
        Flag3 = 1 << 2,
        Flag4 = 1 << 3
    }

    [Test]
    public async Task HasAnyFlag_WithUIntFlags_ReturnsExpectedResults()
    {
        const UIntFlags flags = UIntFlags.Flag1 | UIntFlags.Flag2 | UIntFlags.Flag4;

        using var _ = Assert.Multiple();
        await Assert.That(flags.HasAnyFlag(UIntFlags.Flag1)).IsTrue();
        await Assert.That(flags.HasAnyFlag(UIntFlags.Flag2)).IsTrue();
        await Assert.That(flags.HasAnyFlag(UIntFlags.Flag3)).IsFalse();
        await Assert.That(flags.HasAnyFlag(UIntFlags.Flag4)).IsTrue();
    }

    [Flags]
    private enum ULongFlags : ulong
    {
        Flag1 = 1 << 0,
        Flag2 = 1 << 1,
        Flag3 = 1 << 2,
        Flag4 = 1 << 3
    }

    [Test]
    public async Task HasAnyFlag_WithULongFlags_ReturnsExpectedResults()
    {
        const ULongFlags flags = ULongFlags.Flag1 | ULongFlags.Flag2 | ULongFlags.Flag4;

        using var _ = Assert.Multiple();
        await Assert.That(flags.HasAnyFlag(ULongFlags.Flag1)).IsTrue();
        await Assert.That(flags.HasAnyFlag(ULongFlags.Flag2)).IsTrue();
        await Assert.That(flags.HasAnyFlag(ULongFlags.Flag3)).IsFalse();
        await Assert.That(flags.HasAnyFlag(ULongFlags.Flag4)).IsTrue();
    }
}