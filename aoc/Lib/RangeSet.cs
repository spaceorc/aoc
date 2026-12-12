using System.Collections;
using System.Collections.Generic;
using System.Linq;
using aoc.Lib;
using static System.Math;

namespace aoc;

public sealed class RangeSet : IReadOnlyList<R>
{
    private readonly R[] ranges;

    public static readonly RangeSet Empty = new([]);

    public RangeSet(IEnumerable<R> source)
    {
        var result = new List<R>();
        foreach (var r in source.Where(r => !r.IsEmpty).OrderBy(r => r.Start))
        {
            if (result.Count > 0 && result[^1].End >= r.Start)
                result[^1] = R.FromStartEnd(result[^1].Start, Max(result[^1].End, r.End));
            else
                result.Add(r);
        }

        ranges = [.. result];
    }

    private RangeSet(R[] normalized, bool _) => ranges = normalized;

    public int Count => ranges.Length;
    public R this[int index] => ranges[index];
    public bool IsEmpty => ranges.Length == 0;
    public long Size => ranges.Sum(r => r.Len);

    public bool Contains(long value)
    {
        var i = FirstEndingAfter(value);
        return i < ranges.Length && ranges[i].Contains(value);
    }

    public RangeSet Intersect(R range)
    {
        if (range.IsEmpty)
            return Empty;
        var (lo, hi) = Overlapping(range);
        if (lo >= hi)
            return Empty;
        var result = ranges[lo..hi];
        result[0] = result[0].IntersectWith(range);
        result[^1] = result[^1].IntersectWith(range);
        return new(result, true);
    }

    public RangeSet Except(R range)
    {
        if (range.IsEmpty)
            return this;
        var (lo, hi) = Overlapping(range);
        if (lo >= hi)
            return this;
        var result = new List<R>(ranges.Length + 1);
        result.AddRange(ranges[..lo]);
        var left = ranges[lo].MakeLessThan(range.Start);
        if (!left.IsEmpty)
            result.Add(left);
        var right = ranges[hi - 1].MakeGreaterThanOrEqualTo(range.End);
        if (!right.IsEmpty)
            result.Add(right);
        result.AddRange(ranges[hi..]);
        return new([.. result], true);
    }

    public RangeSet Union(R range) => range.IsEmpty ? this : new(ranges.Append(range));

    public RangeSet Union(RangeSet other) =>
        other.IsEmpty ? this : IsEmpty ? other : new(ranges.Concat(other.ranges));

    public RangeSet Intersect(RangeSet other)
    {
        var result = new List<R>();
        for (int i = 0, j = 0; i < ranges.Length && j < other.ranges.Length;)
        {
            var r = ranges[i].IntersectWith(other.ranges[j]);
            if (!r.IsEmpty)
                result.Add(r);
            if (ranges[i].End < other.ranges[j].End)
                i++;
            else
                j++;
        }

        return new([.. result], true);
    }

    public RangeSet Except(RangeSet other) => other.ranges.Aggregate(this, (set, r) => set.Except(r));

    private (int lo, int hi) Overlapping(R range) =>
        (FirstEndingAfter(range.Start), Alg.BinarySearchLowerBound(0, ranges.Length, i => ranges[i].Start >= range.End));

    private int FirstEndingAfter(long value) =>
        Alg.BinarySearchLowerBound(0, ranges.Length, i => ranges[i].End > value);

    public IEnumerator<R> GetEnumerator() => ((IEnumerable<R>)ranges).GetEnumerator();
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
