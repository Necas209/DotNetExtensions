using System.Diagnostics.CodeAnalysis;

namespace DotNetExtensions.Collections;

public partial class EnumerableExtensions
{
    extension(InvalidOperationException)
    {
        [DoesNotReturn]
        private static void ThrowEmpty() => throw new InvalidOperationException("Sequence contains no elements.");
    }
}