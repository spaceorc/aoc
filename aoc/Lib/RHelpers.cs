using System;
using System.Collections.Generic;
using System.Linq;

namespace aoc;

public static class RHelpers
{
    public static RangeSet ToRangeSet(this IEnumerable<R> ranges) => new(ranges);

    public static IEnumerable<(R range, int count)> Coverage(this IEnumerable<R> ranges) =>
        ranges.Select(r => (r, 1L)).Coverage().Select(x => (x.range, (int)x.weight));

    public static IEnumerable<(R range, long weight)> Coverage(this IEnumerable<(R range, long weight)> ranges)
    {
        var events = ranges
            .Where(r => !r.range.IsEmpty && r.weight != 0)
            .SelectMany(r => new[] { (at: r.range.Start, delta: r.weight), (at: r.range.End, delta: -r.weight) })
            .GroupBy(e => e.at, e => e.delta)
            .Select(g => (at: g.Key, delta: g.Sum()))
            .Where(e => e.delta != 0)
            .OrderBy(e => e.at);

        var weight = 0L;
        var start = 0L;
        foreach (var (at, delta) in events)
        {
            if (weight != 0)
                yield return (R.FromStartEnd(start, at), weight);
            weight += delta;
            start = at;
        }
    }

    public static IEnumerable<(R range, List<T> items)> Overlay<T>(this IEnumerable<T> source, Func<T, R> selector)
    {
        var queue = new PriorityQueue<(R range, T item), long>();
        foreach (var item in source)
        {
            var range = selector(item);
            if (!range.IsEmpty)
                queue.Enqueue((range, item), range.Start);
        }

        R? current = null;
        var items = new List<T>();
        while (queue.TryDequeue(out var next, out _))
        {
            var (range, item) = next;
            if (current is null)
            {
                current = range;
                items.Add(item);
            }
            else if (!current.Intersects(range))
            {
                yield return (current, items);
                current = range;
                items = [item];
            }
            else if (range.Start > current.Start)
            {
                yield return (current.MakeLessThan(range.Start), items);
                foreach (var t in items)
                    queue.Enqueue((current.MakeGreaterThanOrEqualTo(range.Start), t), range.Start);
                current = range;
                items = [item];
            }
            else if (range.End < current.End)
            {
                foreach (var t in items)
                    queue.Enqueue((current.MakeGreaterThanOrEqualTo(range.End), t), range.End);
                current = range;
                items.Add(item);
            }
            else
            {
                if (range.End > current.End)
                    queue.Enqueue((range.MakeGreaterThanOrEqualTo(current.End), item), current.End);
                items.Add(item);
            }
        }

        if (current is not null)
            yield return (current, items);
    }
}
