namespace System;

public static class RangeExtensions
{
    extension(Range range)
    {
        public int Length => range switch
        {
            { Start.IsFromEnd: false, End.IsFromEnd: false } => range.End.Value - range.Start.Value,
            { Start.IsFromEnd: true, End.IsFromEnd: true } => range.Start.Value - range.End.Value,
            _ => -1,
        };
    }
}
