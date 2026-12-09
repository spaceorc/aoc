using System;
using System.Collections.Generic;
using System.Linq;

namespace aoc.Lib;

public partial class Graph<TNode, TEdge>
{
    // Гамильтонов цикл: рёбра цикла в порядке обхода или null, если цикла нет.
    //
    // Задача NP-полная, поэтому это перебор с отсечениями. Хорошо работает на разреженных
    // графах с большим числом вынужденных ходов (сетки, головоломки): у каждого ребра три
    // состояния (не решено / в цикле / вне цикла), после каждого решения протягиваются выводы:
    //   - у вершины ровно два возможных ребра — оба в цикле;
    //   - у вершины уже два ребра в цикле — остальные вне;
    //   - ребро замкнуло бы цикл короче полного — вне;
    //   - граф из возможных рёбер должен быть связным и без мостов.
    // Ветвление — по ребру самой зажатой вершины; глубина рекурсии = числу ветвлений.
    public List<TEdge>? HamiltonianCycle()
    {
        if (adj.Count < 3)
            return null;

        var solver = new CycleSolver(this);
        return solver.Start() && solver.Solve() ? solver.CycleInOrder() : null;
    }

    private sealed class CycleSolver
    {
        private enum Change { Out, In, PathEnd }

        private readonly Graph<TNode, TEdge> graph;
        private readonly int n;
        private readonly (int A, int B)[] ends;
        private readonly int[][] incident;

        private readonly sbyte[] state; // 0 — не решено, 1 — в цикле, -1 — вне
        private readonly int[] inCount;
        private readonly int[] available; // рёбра, которые не исключены
        private readonly int[] pathEnd; // для конца пути — его другой конец
        private int inTotal;
        private readonly Stack<(Change Kind, int X, int Y)> trail = new();
        private readonly Queue<int> queue = new();

        public CycleSolver(Graph<TNode, TEdge> graph)
        {
            this.graph = graph;
            var nodes = graph.adj.Keys.ToArray();
            n = nodes.Length;

            var index = new Dictionary<TNode, int>();
            for (var i = 0; i < n; i++)
                index[nodes[i]] = i;

            ends = graph.edges.Select(e => (index[graph.getA(e)], index[graph.getB(e)])).ToArray();
            incident = nodes.Select(v => graph.adj[v].Select(x => x.Edge).ToArray()).ToArray();
            state = new sbyte[ends.Length];
            inCount = new int[n];
            available = incident.Select(x => x.Length).ToArray();
            pathEnd = Enumerable.Range(0, n).ToArray();
        }

        // Петли исключаются, затем протягиваются выводы по всем вершинам.
        public bool Start()
        {
            for (var e = 0; e < ends.Length; e++)
            {
                if (ends[e].A == ends[e].B && !SetOut(e))
                    return false;
            }

            for (var v = 0; v < n; v++)
                queue.Enqueue(v);

            return Propagate();
        }

        public bool Solve()
        {
            if (inTotal == n)
                return true;

            if (!ConnectedWithoutBridges())
                return false;

            var edge = ChooseEdge();
            foreach (var setIn in new[] { true, false })
            {
                var mark = trail.Count;
                queue.Clear();
                if ((setIn ? SetIn(edge) : SetOut(edge)) && Propagate() && Solve())
                    return true;
                Undo(mark);
            }

            return false;
        }

        public List<TEdge> CycleInOrder()
        {
            var result = new List<TEdge>(n);
            var prevEdge = -1;
            var cur = 0;
            do
            {
                var next = incident[cur].First(e => state[e] == 1 && e != prevEdge);
                result.Add(graph.edges[next]);
                cur = Other(next, cur);
                prevEdge = next;
            } while (cur != 0);

            return result;
        }

        private int Other(int e, int v) => ends[e].A == v ? ends[e].B : ends[e].A;

        // Нерешённое ребро у конца пути с наименьшим выбором; если путей нет — у любой вершины.
        private int ChooseEdge()
        {
            var best = -1;
            var bestScore = int.MaxValue;
            for (var v = 0; v < n; v++)
            {
                if (inCount[v] == 2)
                    continue;

                var unknown = available[v] - inCount[v];
                var score = inCount[v] == 1 ? unknown : unknown + n;
                if (unknown > 0 && score < bestScore)
                    (best, bestScore) = (v, score);
            }

            return incident[best].First(e => state[e] == 0);
        }

        private bool Propagate()
        {
            while (queue.TryDequeue(out var v))
            {
                if (available[v] < 2 || inCount[v] > 2)
                    return false;

                if (inCount[v] == 2 && available[v] > 2)
                {
                    foreach (var e in incident[v])
                        if (state[e] == 0 && !SetOut(e))
                            return false;
                }
                else if (available[v] == 2 && inCount[v] < 2)
                {
                    foreach (var e in incident[v])
                        if (state[e] == 0 && !SetIn(e))
                            return false;
                }
            }

            return true;
        }

        private bool SetOut(int e)
        {
            if (state[e] != 0)
                return state[e] == -1;

            state[e] = -1;
            var (a, b) = ends[e];
            available[a]--;
            available[b]--;
            trail.Push((Change.Out, e, 0));
            queue.Enqueue(a);
            queue.Enqueue(b);
            return true;
        }

        private bool SetIn(int e)
        {
            if (state[e] != 0)
                return state[e] == 1;

            var (a, b) = ends[e];
            if (inCount[a] >= 2 || inCount[b] >= 2)
                return false;

            var (endA, endB) = (pathEnd[a], pathEnd[b]);
            var closes = endA == b;
            if (closes && inTotal + 1 != n)
                return false;

            state[e] = 1;
            inCount[a]++;
            inCount[b]++;
            inTotal++;
            trail.Push((Change.In, e, 0));
            queue.Enqueue(a);
            queue.Enqueue(b);

            if (closes)
                return true;

            trail.Push((Change.PathEnd, endA, pathEnd[endA]));
            trail.Push((Change.PathEnd, endB, pathEnd[endB]));
            pathEnd[endA] = endB;
            pathEnd[endB] = endA;

            // Ребро между концами нового пути замкнуло бы короткий цикл.
            if (inTotal + 1 < n)
            {
                foreach (var ce in incident[endA])
                {
                    if (state[ce] == 0 && Other(ce, endA) == endB && !SetOut(ce))
                        return false;
                }
            }

            return true;
        }

        private void Undo(int mark)
        {
            while (trail.Count > mark)
            {
                var (kind, x, y) = trail.Pop();
                switch (kind)
                {
                    case Change.Out:
                        state[x] = 0;
                        available[ends[x].A]++;
                        available[ends[x].B]++;
                        break;
                    case Change.In:
                        state[x] = 0;
                        inCount[ends[x].A]--;
                        inCount[ends[x].B]--;
                        inTotal--;
                        break;
                    case Change.PathEnd:
                        pathEnd[x] = y;
                        break;
                }
            }
        }

        // Граф из неисключённых рёбер связен и не имеет мостов (итеративный Тарьян по индексам).
        private bool ConnectedWithoutBridges()
        {
            var tin = new int[n];
            var low = new int[n];
            Array.Fill(tin, -1);
            var stack = new Stack<(int Node, int ParentEdge, int Next)>();
            var timer = 0;

            tin[0] = low[0] = timer++;
            stack.Push((0, -1, 0));
            while (stack.TryPop(out var frame))
            {
                var (v, parentEdge, next) = frame;
                if (next < incident[v].Length)
                {
                    stack.Push((v, parentEdge, next + 1));
                    var e = incident[v][next];
                    if (e == parentEdge || state[e] == -1)
                        continue;

                    var u = Other(e, v);
                    if (tin[u] >= 0)
                        low[v] = Math.Min(low[v], tin[u]);
                    else
                    {
                        tin[u] = low[u] = timer++;
                        stack.Push((u, e, 0));
                    }

                    continue;
                }

                if (stack.TryPeek(out var parent))
                {
                    low[parent.Node] = Math.Min(low[parent.Node], low[v]);
                    if (low[v] > tin[parent.Node])
                        return false;
                }
            }

            return timer == n;
        }
    }
}
