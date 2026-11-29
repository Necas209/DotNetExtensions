using System.Drawing;
using DotNetExtensions.Core;

namespace DotNetExtensions.Tests.Core;

public class PointExtensionsTests
{
    [Test]
    public async Task GetNeighbors_WithOrigin_ReturnsExpectedNeighbors()
    {
        var point = new Point(0, 0);
        var (left, right, top, bottom) = point.GetNeighbors();

        using var _ = Assert.Multiple();
        await Assert.That(left).IsEqualTo(new Point(-1, 0));
        await Assert.That(right).IsEqualTo(new Point(1, 0));
        await Assert.That(top).IsEqualTo(new Point(0, -1));
        await Assert.That(bottom).IsEqualTo(new Point(0, 1));
    }

    [Test]
    public async Task GetCorners_WithOrigin_ReturnsExpectedCorners()
    {
        var point = new Point(0, 0);
        var (topLeft, topRight, bottomLeft, bottomRight) = point.GetCorners();

        using var _ = Assert.Multiple();
        await Assert.That(topLeft).IsEqualTo(new Point(-1, -1));
        await Assert.That(topRight).IsEqualTo(new Point(1, -1));
        await Assert.That(bottomLeft).IsEqualTo(new Point(-1, 1));
        await Assert.That(bottomRight).IsEqualTo(new Point(1, 1));
    }

    [Test]
    public async Task ManhattanDistance_WithPositiveCoordinates_ReturnsExpectedDistance()
    {
        var point = new Point(0, 0);
        var other = new Point(3, 4);
        await Assert.That(point.ManhattanDistance(other)).IsEqualTo(7);
    }

    [Test]
    public async Task ManhattanDistance_WithSamePoint_ReturnsZero()
    {
        var point = new Point(0, 0);
        var other = new Point(0, 0);
        await Assert.That(point.ManhattanDistance(other)).IsZero();
    }

    [Test]
    public async Task ManhattanDistance_WithNegativeCoordinates_ReturnsExpectedDistance()
    {
        var point = new Point(0, 0);
        var other = new Point(-3, -4);
        await Assert.That(point.ManhattanDistance(other)).IsEqualTo(7);
    }
}