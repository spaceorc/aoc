using System;
using System.Collections.Generic;
using System.Linq;

namespace aoc.Lib;

// Неориентированный граф. Рёбра хранятся как есть (TEdge) — алгоритмы возвращают
// исходные рёбра, а не пары вершин. Кратные рёбра допустимы.
//
// Как создать:
//   Graph.FromEdges([(a, b), (b, c)])                      — рёбра-пары
//   Graph.FromEdges(edges, e => e.From, e => e.To)        — свои рёбра
//   Graph.FromAdjacency(dict)                             — node -> соседи (a-b и b-a — одно ребро)
//   Graph.FromNeighbours(starts, v => соседи)             — как для Search.Bfs: обойдёт всё достижимое
public static class Graph
{
    public static Graph<TNode, (TNode A, TNode B)> FromEdges<TNode>(IEnumerable<(TNode A, TNode B)> edges)
        where TNode : notnull => new(edges, e => e.A, e => e.B);

    public static Graph<TNode, TEdge> FromEdges<TNode, TEdge>(
        IEnumerable<TEdge> edges,
        Func<TEdge, TNode> getA,
        Func<TEdge, TNode> getB
    ) where TNode : notnull => new(edges, getA, getB);

    public static Graph<TNode, (TNode A, TNode B)> FromAdjacency<TNode, TNeighbours>(
        IEnumerable<KeyValuePair<TNode, TNeighbours>> adjacency
    ) where TNode : notnull where TNeighbours : IEnumerable<TNode>
    {
        var list = adjacency.ToList();
        return new(
            UniquePairs(list.SelectMany(x => x.Value.Select(n => (x.Key, n)))),
            e => e.A,
            e => e.B,
            list.Select(x => x.Key)
        );
    }

    public static Graph<TNode, (TNode A, TNode B)> FromNeighbours<TNode>(
        IEnumerable<TNode> starts,
        Func<TNode, IEnumerable<TNode>> getNeighbours
    ) where TNode : notnull
    {
        var nodes = Search.Bfs(starts, getNeighbours).Select(x => x.State).ToList();
        return new(
            UniquePairs(nodes.SelectMany(v => getNeighbours(v).Select(n => (v, n)))),
            e => e.A,
            e => e.B,
            nodes
        );
    }

    // a-b и b-a — одно ребро.
    private static IEnumerable<(TNode A, TNode B)> UniquePairs<TNode>(IEnumerable<(TNode A, TNode B)> pairs)
    {
        var seen = new HashSet<(TNode, TNode)>();
        foreach (var (a, b) in pairs)
        {
            if (!seen.Contains((b, a)) && seen.Add((a, b)))
                yield return (a, b);
        }
    }
}

public partial class Graph<TNode, TEdge> where TNode : notnull
{
    private readonly Func<TEdge, TNode> getA;
    private readonly Func<TEdge, TNode> getB;
    private readonly List<TEdge> edges;
    private readonly Dictionary<TNode, List<(int Edge, TNode Node)>> adj = new();

    // nodes — дополнительные вершины (например, изолированные); вершины рёбер добавляются сами.
    public Graph(IEnumerable<TEdge> edges, Func<TEdge, TNode> getA, Func<TEdge, TNode> getB, IEnumerable<TNode>? nodes = null)
    {
        this.getA = getA;
        this.getB = getB;
        this.edges = edges.ToList();

        foreach (var node in nodes ?? [])
            Adj(node);

        for (var i = 0; i < this.edges.Count; i++)
        {
            var (a, b) = Ends(this.edges[i]);
            Adj(a).Add((i, b));
            if (!EqualityComparer<TNode>.Default.Equals(a, b))
                Adj(b).Add((i, a));
        }
    }

    public IReadOnlyCollection<TNode> Nodes => adj.Keys;
    public IReadOnlyList<TEdge> Edges => edges;

    public (TNode A, TNode B) Ends(TEdge edge) => (getA(edge), getB(edge));
    public TNode Other(TEdge edge, TNode node) => EqualityComparer<TNode>.Default.Equals(getA(edge), node) ? getB(edge) : getA(edge);

    public bool Contains(TNode node) => adj.ContainsKey(node);
    public int Degree(TNode node) => adj.TryGetValue(node, out var list) ? list.Count : 0;
    public IEnumerable<TNode> Neighbours(TNode node) => AdjOf(node).Select(x => x.Node);
    public IEnumerable<TEdge> EdgesOf(TNode node) => AdjOf(node).Select(x => edges[x.Edge]);

    // Тот же граф с частью рёбер; вершины остаются все.
    public Graph<TNode, TEdge> Where(Func<TEdge, bool> predicate) => new(edges.Where(predicate), getA, getB, Nodes);

    public IEnumerable<SearchPathItem<TNode>> Bfs(params IEnumerable<TNode> starts) => Search.Bfs(starts, Neighbours);
    public IEnumerable<SearchPathItem<TNode>> Dfs(params IEnumerable<TNode> starts) => Search.Dfs(starts, Neighbours);

    // Компоненты связности.
    public List<HashSet<TNode>> Components()
    {
        var used = new HashSet<TNode>();
        var result = new List<HashSet<TNode>>();
        foreach (var node in Nodes)
        {
            if (used.Contains(node))
                continue;

            var component = Bfs(node).Select(x => x.State).ToHashSet();
            used.UnionWith(component);
            result.Add(component);
        }

        return result;
    }

    // Мосты: рёбра, после удаления которых растёт число компонент. Кратное ребро мостом не бывает.
    public List<TEdge> Bridges()
    {
        var result = new List<TEdge>();
        Lowlink((parent, _, child, edge, tin, low) =>
        {
            if (low[child] > tin[parent])
                result.Add(edges[edge]);
        });
        return result;
    }

    // Точки сочленения: вершины, после удаления которых растёт число компонент.
    public HashSet<TNode> ArticulationPoints()
    {
        var result = new HashSet<TNode>();
        var rootChildren = new Dictionary<TNode, int>();
        Lowlink((parent, parentIsRoot, child, _, tin, low) =>
        {
            if (parentIsRoot)
                rootChildren[parent] = rootChildren.GetValueOrDefault(parent) + 1;
            else if (low[child] >= tin[parent])
                result.Add(parent);
        });
        result.UnionWith(rootChildren.Where(x => x.Value > 1).Select(x => x.Key));
        return result;
    }

    // Итеративный DFS Тарьяна: tin — время входа, low — минимальное tin, достижимое из поддерева
    // с одним обратным ребром. onChildDone(parent, parentIsRoot, child, edge, tin, low) вызывается,
    // когда поддерево child (вход по edge) обработано.
    private void Lowlink(Action<TNode, bool, TNode, int, Dictionary<TNode, int>, Dictionary<TNode, int>> onChildDone)
    {
        var tin = new Dictionary<TNode, int>();
        var low = new Dictionary<TNode, int>();
        var stack = new Stack<(TNode Node, int ParentEdge, int Next)>();
        var timer = 0;

        foreach (var start in Nodes)
        {
            if (tin.ContainsKey(start))
                continue;

            Enter(start, -1);
            while (stack.TryPop(out var frame))
            {
                var (v, parentEdge, next) = frame;
                var neighbours = adj[v];
                if (next < neighbours.Count)
                {
                    stack.Push((v, parentEdge, next + 1));
                    var (edge, u) = neighbours[next];
                    if (edge == parentEdge)
                        continue;

                    if (tin.TryGetValue(u, out var tinU))
                        low[v] = Math.Min(low[v], tinU);
                    else
                        Enter(u, edge);
                    continue;
                }

                if (stack.TryPeek(out var parent))
                {
                    low[parent.Node] = Math.Min(low[parent.Node], low[v]);
                    onChildDone(parent.Node, parent.ParentEdge == -1, v, parentEdge, tin, low);
                }
            }
        }

        return;

        void Enter(TNode node, int parentEdge)
        {
            tin[node] = low[node] = timer++;
            stack.Push((node, parentEdge, 0));
        }
    }

    private List<(int Edge, TNode Node)> Adj(TNode node)
    {
        if (!adj.TryGetValue(node, out var list))
            adj[node] = list = [];
        return list;
    }

    private IEnumerable<(int Edge, TNode Node)> AdjOf(TNode node) => adj.TryGetValue(node, out var list) ? list : [];
}
