using System;
using System.Collections.Generic;
using System.Linq;
using static System.Math;

namespace aoc;

public record R(long Start, long Len)
{
    public long End => Start + Len;
    public long EndInclusive => End - 1;
    public bool IsEmpty => Len <= 0;
    public bool Touches(R other) => End == other.Start || Start == other.End;
    public bool Intersects(R other) => !IntersectWith(other).IsEmpty;
    public bool Contains(long value) => value >= Start && value < End;
    public R IntersectWith(R other) => FromStartEnd(Max(Start, other.Start), Min(End, other.End));
    public R MakeGreaterThan(long value) => FromStartEnd(Max(Start, value + 1), End);
    public R MakeLessThan(long value) => FromStartEnd(Start, Min(End, value));
    public R MakeGreaterThanOrEqualTo(long value) => FromStartEnd(Max(Start, value), End);
    public R MakeLessThanOrEqualTo(long value) => FromStartEnd(Start, Min(End, value + 1));
    public R UnionWith(R other) => FromStartEnd(Min(Start, other.Start), Max(End, other.End));
    public R Shift(long delta) => this with { Start = Start + delta };
    public static R FromStartEnd(long start, long end) => new(start, end - start);
    public static R FromStartEndInclusive(long start, long endInclusive) => new(start, endInclusive - start + 1);

    public IEnumerable<R> ExceptWith(IEnumerable<R> others)
    {
        var s = Start;
        foreach (var u in others.OrderBy(x => x.Start))
        {
            var part = FromStartEnd(s, u.Start);
            if (!part.IsEmpty)
                yield return part;
            s = u.End;
        }

        var lastPart = FromStartEnd(s, End);
        if (!lastPart.IsEmpty)
            yield return lastPart;
    }

    public static IEnumerable<R> MergeOrderedByStart(IEnumerable<R> a, IEnumerable<R> b)
    {
        using var enumeratorA = a.GetEnumerator();
        using var enumeratorB = b.GetEnumerator();
        var moveNextA = enumeratorA.MoveNext();
        var moveNextB = enumeratorB.MoveNext();

        while (moveNextA && moveNextB)
        {
            if (enumeratorA.Current.Start < enumeratorB.Current.Start)
            {
                yield return enumeratorA.Current;
                moveNextA = enumeratorA.MoveNext();
            }
            else
            {
                yield return enumeratorB.Current;
                moveNextB = enumeratorB.MoveNext();
            }
        }

        while (moveNextA)
        {
            yield return enumeratorA.Current;
            moveNextA = enumeratorA.MoveNext();
        }

        while (moveNextB)
        {
            yield return enumeratorB.Current;
            moveNextB = enumeratorB.MoveNext();
        }
    }

    public static IEnumerable<(R range, List<T> item)> SplitAll<T>(IEnumerable<T> source, Func<T, R> selector)
    {
        var queue = new PriorityQueue<(R range, T item), long>();
        foreach (var item in source) 
            queue.Enqueue((selector(item), item), selector(item).Start);

        R? current = null;
        List<T> curList = new List<T>();
        while (queue.Count > 0)
        {
            var next = queue.Dequeue();
            var range = next.range;
            if (current is null)
            {
                current = range;
                curList.Add(next.item);
            }
            else if (!current.Intersects(range))
            {
                yield return (current, curList);
                curList = [next.item];
                current = range;
            }
            else if (range.Start > current.Start)
            {
                yield return (current.MakeLessThan(range.Start), curList);
                foreach (var curItem in curList)
                    queue.Enqueue((current.MakeGreaterThanOrEqualTo(range.Start), curItem), range.Start);
                curList = [next.item];
                current = range;
            }
            else if (range.End == current.End)
            {
                curList.Add(next.item);
            }
            else if (range.End < current.End)
            {
                foreach (var curItem in curList)
                    queue.Enqueue((current.MakeGreaterThanOrEqualTo(range.End), curItem), range.End);
                curList.Add(next.item);
                current = FromStartEnd(current.Start, range.End);
            }
            else if (range.End > current.End)
            {
                curList.Add(next.item);
                queue.Enqueue((range.MakeGreaterThanOrEqualTo(current.End), next.item), current.End);
            }
        }
        if (current is not null)
            yield return (current, curList);
        

        // R? current = null;
        // List<T> curList = new List<T>();
        // foreach (var item in source)
        // {
        //     var range = selector(item);
        //     if (current is null)
        //     {
        //         current = range;
        //         curList.Add(item);
        //     }
        //     else if (!current.Intersects(range))
        //     {
        //         yield return (current, curList);
        //         curList = new List<T>();
        //         current = range;
        //         curList.Add(item);
        //     }
        //     else
        //     {
        //         
        //     }
        // }
    }

    public static IEnumerable<R> UnionOrderedByStart(IEnumerable<R> ranges)
    {
        R? current = null; 
        foreach (var r in ranges)
        {
            if (current is null)
                current = r;
            else if (current.Intersects(r) || current.Touches(r)) 
                current = current.UnionWith(r);
            else
            {
                yield return current;
                current = r;
            }
        }
        
        if (current is not null)
            yield return current;
    }

    public static IEnumerable<R> UnionMergedOrderedByStart(IEnumerable<R> a, IEnumerable<R> b)
    {
        return UnionOrderedByStart(MergeOrderedByStart(a, b));
    }
}
