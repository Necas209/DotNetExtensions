namespace DotNetExtensions.Collections;

public static partial class EnumerableExtensions
{
    /// <param name="source">The source sequence.</param>
    /// <typeparam name="T">The type of elements in the source sequence.</typeparam>
    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Returns a sequence of overlapping quintuples (groups of five consecutive elements) from the source sequence.
        /// </summary>
        /// <returns>
        /// A sequence of tuples containing quintuples of consecutive elements from the source.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if the <paramref name="source"/> is <c>null</c>.
        /// </exception>
        public IEnumerable<(T First, T Second, T Third, T Fourth, T Fifth)> Quintuples()
        {
            ArgumentNullException.ThrowIfNull(source);

            return QuintuplesInternal(source);
        }
    }

    private static IEnumerable<(T First, T Second, T Third, T Fourth, T Fifth)> QuintuplesInternal<T>(
        IEnumerable<T> source)
    {
        const int count = 5;
        var window = new Queue<T>(count);

        foreach (var item in source)
        {
            window.Enqueue(item);
            if (window.Count > count)
                window.Dequeue();

            if (window.Count != count) continue;

            var arr = window.ToArray();
            yield return (arr[0], arr[1], arr[2], arr[3], arr[4]);
        }
    }
}