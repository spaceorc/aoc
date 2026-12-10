using System;
using System.Collections.Generic;
using System.Linq;

namespace aoc.Lib;

public static class Search
{
    public static IEnumerable<SearchPathItem<TState>> Bfs<TState>(
        IEnumerable<TState> startFrom,
        Func<TState, IEnumerable<TState>> getNextStates,
        long maxDistance = long.MaxValue
    )
        where TState : notnull => Bfs(startFrom, getNextStates, state => state, maxDistance);

    // getKey — по какому ключу считать состояния одинаковыми (например, для массивов
    // или когда часть состояния не важна). Из состояний с одним ключом берётся первое найденное.
    public static IEnumerable<SearchPathItem<TState>> Bfs<TState, TKey>(
        IEnumerable<TState> startFrom,
        Func<TState, IEnumerable<TState>> getNextStates,
        Func<TState, TKey> getKey,
        long maxDistance = long.MaxValue
    )
        where TKey : notnull
    {
        var queue = new Queue<SearchPathItem<TState>>();
        var used = new Dictionary<TKey, SearchPathItem<TState>>();
        foreach (var state in startFrom)
        {
            if (!used.TryAdd(getKey(state), new SearchPathItem<TState>(state, 0, null)))
                continue;
            queue.Enqueue(used[getKey(state)]);
        }

        while (queue.TryDequeue(out var curItem))
        {
            yield return curItem;

            if (curItem.Distance >= maxDistance)
                continue;

            foreach (var next in getNextStates(curItem.State))
            {
                var key = getKey(next);
                if (used.TryGetValue(key, out var prev))
                {
                    if (prev.Distance == curItem.Distance + 1)
                        prev.Predecessors.Add(curItem);
                    continue;
                }

                var nextItem = new SearchPathItem<TState>(next, curItem.Distance + 1, curItem);
                used.Add(key, nextItem);
                queue.Enqueue(nextItem);
            }
        }
    }

    // Обход в глубину без рекурсии. Вершины выдаются в порядке входа (preorder);
    // Distance — глубина в дереве обхода, Prev — откуда пришли. Старты обходятся по очереди.
    public static IEnumerable<SearchPathItem<TState>> Dfs<TState>(
        IEnumerable<TState> startFrom,
        Func<TState, IEnumerable<TState>> getNextStates,
        long maxDistance = long.MaxValue
    )
        where TState : notnull
    {
        var used = new HashSet<TState>();
        var stack = new Stack<(SearchPathItem<TState> Item, IEnumerator<TState> Next)>();
        foreach (var start in startFrom)
        {
            if (!used.Add(start))
                continue;

            var startItem = new SearchPathItem<TState>(start, 0, null);
            yield return startItem;
            Push(startItem);

            while (stack.TryPeek(out var top))
            {
                if (!top.Next.MoveNext())
                {
                    top.Next.Dispose();
                    stack.Pop();
                    continue;
                }

                var next = top.Next.Current;
                if (!used.Add(next))
                    continue;

                var nextItem = new SearchPathItem<TState>(next, top.Item.Distance + 1, top.Item);
                yield return nextItem;
                Push(nextItem);
            }
        }

        void Push(SearchPathItem<TState> item) => stack.Push((
            item,
            item.Distance >= maxDistance ? Enumerable.Empty<TState>().GetEnumerator() : getNextStates(item.State).GetEnumerator()
        ));
    }

    public static IEnumerable<SearchPathItem<TState>> Dijkstra<TState>(
        IEnumerable<TState> startFrom,
        Func<TState, IEnumerable<(TState state, long distance)>> getNextStates,
        long maxDistance = long.MaxValue
    )
        where TState : notnull
    {
        var queue = new PriorityQueue<TState, long>();
        var used = new Dictionary<TState, SearchPathItem<TState>>();
        foreach (var state in startFrom)
        {
            queue.Enqueue(state, 0);
            used.Add(state, new SearchPathItem<TState>(state, 0, null));
        }

        while (queue.TryDequeue(out var cur, out var curDistance))
        {
            var curItem = used[cur];
            if (curItem.Distance != curDistance)
                continue;

            yield return curItem;
            if (curItem.Distance >= maxDistance)
                continue;

            foreach (var (nextState, distance) in getNextStates(cur))
            {
                if (used.TryGetValue(nextState, out var prevItem))
                {
                    if (prevItem.Distance == curItem.Distance + distance)
                    {
                        prevItem.Predecessors.Add(curItem);
                        continue;
                    }

                    if (prevItem.Distance < curItem.Distance + distance)
                        continue;
                }

                used[nextState] = new SearchPathItem<TState>(nextState, curItem.Distance + distance, curItem);
                queue.Enqueue(nextState, new SearchPathItem<TState>(nextState, curItem.Distance + distance, curItem).Distance);
            }
        }
    }

    // A*: как Dijkstra, но очередь упорядочена по Distance + heuristic(state).
    // heuristic — нижняя оценка оставшегося пути до цели; она не должна её завышать
    // (и лучше, чтобы была согласованной: h(a) <= d(a, b) + h(b)), иначе Distance может быть не минимальным.
    // Состояния выдаются в порядке извлечения из очереди; обычно ищут First(x => цель).
    public static IEnumerable<SearchPathItem<TState>> AStar<TState>(
        IEnumerable<TState> startFrom,
        Func<TState, IEnumerable<(TState state, long distance)>> getNextStates,
        Func<TState, long> heuristic,
        long maxDistance = long.MaxValue
    )
        where TState : notnull => AStar(startFrom, getNextStates, heuristic, state => state, maxDistance);

    // Все шаги стоят 1.
    public static IEnumerable<SearchPathItem<TState>> AStar<TState>(
        IEnumerable<TState> startFrom,
        Func<TState, IEnumerable<TState>> getNextStates,
        Func<TState, long> heuristic,
        long maxDistance = long.MaxValue
    )
        where TState : notnull => AStar(startFrom, s => getNextStates(s).Select(n => (n, 1L)), heuristic, state => state, maxDistance);

    public static IEnumerable<SearchPathItem<TState>> AStar<TState, TKey>(
        IEnumerable<TState> startFrom,
        Func<TState, IEnumerable<TState>> getNextStates,
        Func<TState, long> heuristic,
        Func<TState, TKey> getKey,
        long maxDistance = long.MaxValue
    )
        where TKey : notnull => AStar(startFrom, s => getNextStates(s).Select(n => (n, 1L)), heuristic, getKey, maxDistance);

    // getKey — по какому ключу считать состояния одинаковыми, как в Bfs.
    public static IEnumerable<SearchPathItem<TState>> AStar<TState, TKey>(
        IEnumerable<TState> startFrom,
        Func<TState, IEnumerable<(TState state, long distance)>> getNextStates,
        Func<TState, long> heuristic,
        Func<TState, TKey> getKey,
        long maxDistance = long.MaxValue
    )
        where TKey : notnull
    {
        var queue = new PriorityQueue<SearchPathItem<TState>, long>();
        var best = new Dictionary<TKey, SearchPathItem<TState>>();
        var closed = new HashSet<TKey>();
        foreach (var state in startFrom)
        {
            var item = new SearchPathItem<TState>(state, 0, null);
            if (best.TryAdd(getKey(state), item))
                queue.Enqueue(item, heuristic(state));
        }

        while (queue.TryDequeue(out var cur, out _))
        {
            var key = getKey(cur.State);
            if (!ReferenceEquals(best[key], cur) || !closed.Add(key))
                continue; // устаревшая запись: потом нашёлся путь короче

            yield return cur;
            if (cur.Distance >= maxDistance)
                continue;

            foreach (var (next, distance) in getNextStates(cur.State))
            {
                var nextKey = getKey(next);
                var nextDistance = cur.Distance + distance;
                if (best.TryGetValue(nextKey, out var prev))
                {
                    if (prev.Distance == nextDistance)
                    {
                        prev.Predecessors.Add(cur);
                        continue;
                    }

                    if (prev.Distance < nextDistance || closed.Contains(nextKey))
                        continue;
                }

                var nextItem = new SearchPathItem<TState>(next, nextDistance, cur);
                best[nextKey] = nextItem;
                queue.Enqueue(nextItem, nextDistance + heuristic(next));
            }
        }
    }
}
