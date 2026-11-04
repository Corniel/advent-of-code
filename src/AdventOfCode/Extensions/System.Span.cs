using System.Runtime.CompilerServices;

namespace System;

public static class CharSpans
{
    extension(span chars)
    {
        [Pure]
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool Is(span other)
            => chars.Equals(other, StringComparison.Ordinal);
    }
}
