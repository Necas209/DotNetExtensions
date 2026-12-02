using System.Numerics;

namespace DotNetExtensions.Collections;

public partial class EnumerableExtensions
{
    /// <param name="source">The source sequence.</param>
    /// <typeparam name="T">
    /// The type of elements in the source sequence. Must implement <see cref="IBitwiseOperators{TSelf,TOther,TResult}"/>.
    /// </typeparam>
    extension<T>(IEnumerable<T> source) where T : IBitwiseOperators<T, T, T>
    {
        /// <summary>
        /// Returns the bitwise AND of all elements in the source sequence.
        /// </summary>
        /// <returns>The bitwise AND of all elements in the source sequence.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="source"/> is empty.</exception>
        public T And() => source.Aggregate((x, y) => x & y);

        /// <summary>
        /// Returns the bitwise OR of all elements in the source sequence.
        /// </summary>
        /// <returns>The bitwise OR of all elements in the source sequence.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="source"/> is <c>null</c>.</exception>
        /// <exception cref="InvalidOperationException">Thrown if the <paramref name="source"/> contains no elements.</exception>
        public T Or() => source.Aggregate((x, y) => x | y);

        /// <summary>
        /// Returns the bitwise XOR of all elements in the source sequence.
        /// </summary>
        /// <returns>The bitwise XOR of all elements in the source sequence.</returns>
        /// <exception cref="ArgumentNullException">Thrown if the <paramref name="source"/> is <c>null</c>.</exception>
        /// <exception cref="InvalidOperationException">Thrown if the <paramref name="source"/> contains no elements.</exception>
        public T Xor() => source.Aggregate((x, y) => x ^ y);
    }
}