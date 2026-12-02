using System.Numerics;

namespace DotNetExtensions.Collections;

public partial class EnumerableExtensions
{
    /// <param name="source">The source sequence.</param>
    /// <typeparam name="T">
    /// The type of elements in the source sequence.
    /// Must implement <see cref="IMultiplyOperators{TSelf,TOther,TResult}"/>.
    /// </typeparam>
    extension<T>(IEnumerable<T> source) where T : IMultiplyOperators<T, T, T>
    {
        /// <summary>
        /// Returns the product of all elements in the source sequence.
        /// </summary>
        /// <returns>The product of all elements in the source sequence.</returns>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
        /// <exception cref="InvalidOperationException"><paramref name="source"/> is empty.</exception>
        public T Product() => source.Aggregate((x, y) => x * y);
    }

    /// <param name="source">The source sequence.</param>
    /// <typeparam name="T">The type of elements in the source sequence.</typeparam>
    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Returns the product of the elements in the sequence, given by the specified selector.
        /// </summary>
        /// <param name="selector">The selector that produces the value to be multiplied.</param>
        /// <typeparam name="TResult">
        /// The type of the result. Must implement <see cref="IMultiplyOperators{TLeft, TRight, TResult}"/>.
        /// </typeparam>
        /// <returns>The product of the elements in the sequence.</returns>
        /// <exception cref="ArgumentNullException">
        /// <paramref name="source"/> or <paramref name="selector"/> is <see langword="null"/>.
        /// </exception>
        /// <exception cref="InvalidOperationException"><paramref name="source"/> is empty.</exception>
        public TResult Product<TResult>(Func<T, TResult> selector)
            where TResult : IMultiplyOperators<TResult, TResult, TResult> =>
            source.Select(selector).Product();
    }
}