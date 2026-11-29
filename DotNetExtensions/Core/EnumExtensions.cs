using System.Numerics;
using System.Runtime.CompilerServices;

namespace DotNetExtensions.Core;

/// <summary>
/// Provides extension methods for working with enumeration types.
/// </summary>
public static class EnumExtensions
{
    /// <param name="value">The enumeration value to check.</param>
    /// <typeparam name="TEnum">The enumeration type. Must be an unmanaged type that inherits from <see cref="Enum"/>.</typeparam>
    extension<TEnum>(TEnum value) where TEnum : unmanaged, Enum
    {
        /// <summary>
        /// Determines whether any of the specified flags are set in the enumeration value.
        /// </summary>
        /// <param name="flags">The flag or combination of flags to check for.</param>
        /// <returns><c>true</c> if any of the specified flags are set in <paramref name="value"/>; otherwise, <c>false</c>.</returns>
        /// <exception cref="Exception">
        /// Thrown if the size of the enumeration type does not match a known enum backing type
        /// (byte, ushort, int, or long).
        /// </exception>
        /// <remarks>
        /// This method uses unsafe code to determine the backing type of the enumeration and perform
        /// bitwise operations to check for flags efficiently.
        /// </remarks>
        public bool HasAnyFlag(TEnum flags)
        {
            return Unsafe.SizeOf<TEnum>() switch
            {
                sizeof(byte) => CheckFlag<byte>(),
                sizeof(ushort) => CheckFlag<ushort>(),
                sizeof(ulong) => CheckFlag<ulong>(),
                _ => CheckFlag<uint>() // The default case is for 4-byte enums (int and uint).
            };

            bool CheckFlag<T>() where T : struct, IBinaryInteger<T> =>
                (Unsafe.As<TEnum, T>(ref value) & Unsafe.As<TEnum, T>(ref flags)) != T.Zero;
        }
    }
}