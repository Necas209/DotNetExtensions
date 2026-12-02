namespace DotNetExtensions.Collections;

public static partial class EnumerableExtensions
{
    /// <param name="source">The input sequence from which pairs are generated.</param>
    /// <typeparam name="T">The element type of the sequence.</typeparam>
    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Returns all unique unordered pairs from <paramref name="source"/>
        /// where each pair contains two distinct elements from the sequence.
        /// The order within each pair follows the original sequence order ('First' comes before 'Second').
        /// </summary>
        /// <returns>
        /// An <see cref="IEnumerable{T}"/> of tuples where each tuple contains two distinct elements
        /// from the source: (First, Second).
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> is <see langword="null"/>.</exception>
        public IEnumerable<(T First, T Second)> Pairs()
        {
            ArgumentNullException.ThrowIfNull(source);
            var array = source as IList<T> ?? [.. source];
            return PairsInternal(array);
        }
    }

    /// <summary>
    /// Internal implementation that lists all unique unordered index pairs from an indexed buffer.
    /// </summary>
    /// <typeparam name="T">The element type of the buffer.</typeparam>
    /// <param name="buffer">An indexed collection (e.g. <see cref="IList{T}"/>) to list pairs from.</param>
    /// <returns>An <see cref="IEnumerable{T}"/> of tuples (First, Second) for every pair where First precedes Second.</returns>
    private static IEnumerable<(T First, T Second)> PairsInternal<T>(IList<T> buffer)
    {
        for (var i = 0; i < buffer.Count; i++)
        {
            for (var j = i + 1; j < buffer.Count; j++)
            {
                yield return (buffer[i], buffer[j]);
            }
        }
    }
}