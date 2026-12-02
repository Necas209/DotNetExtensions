namespace DotNetExtensions.Collections;

public static partial class EnumerableExtensions
{
    /// <param name="source">The sequence of elements to choose combinations from.</param>
    /// <typeparam name="T">The type of the elements in the source sequence.</typeparam>
    extension<T>(IEnumerable<T> source)
    {
        /// <summary>
        /// Generates all possible combinations of a specified length from the given source sequence.
        /// </summary>
        /// <param name="length">The length of each combination.</param>
        /// <returns>
        /// A sequence of combinations, where each combination is represented as a <see cref="List{T}"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException">
        /// Thrown if the <paramref name="source"/> is <c>null</c>.
        /// </exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown if the <paramref name="length"/> is negative.
        /// </exception>
        public IEnumerable<List<T>> Combinations(int length)
        {
            ArgumentNullException.ThrowIfNull(source);
            ArgumentOutOfRangeException.ThrowIfNegative(length);

            if (length == 0)
                return [[]];

            if (source.TryGetNonEnumeratedCount(out var count))
                return length.CompareTo(count) switch
                {
                    > 0 => [],
                    0 => [[.. source]],
                    < 0 => CombinationsInternal(source, length)
                };

            return CombinationsInternal(source, length);
        }
    }

    private static IEnumerable<List<T>> CombinationsInternal<T>(IEnumerable<T> source, int length)
    {
        var array = source as IList<T> ?? [.. source];
        if (length > array.Count)
            yield break;

        // Stack to hold the current state for iteration
        var stack = new Stack<(int Index, List<T> Combination)>();
        stack.Push((-1, []));

        while (stack.Count > 0)
        {
            var (index, combination) = stack.Pop();

            // If the combination is complete, yield it
            if (combination.Count == length)
            {
                yield return combination;
                continue;
            }

            // Push next elements onto the stack in reverse order to ensure the correct order
            for (var i = array.Count - 1; i > index; i--)
            {
                var newCombination = new List<T>(combination) { array[i] };
                stack.Push((i, newCombination));
            }
        }
    }
}