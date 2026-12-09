using System;
using System.Collections.Generic;
using System.Linq;
using aoc.Lib;

namespace aoc.aoc2026.day9;

// Day 9: Peaceful Parlor (Мирное кафе-мороженое)
//
// --- Сказка, часть 1 ---
//
// На самом деле эльфам не нужна никакая поставка из этого кафе-мороженого.
// Они просто хотели остановиться поесть *мороженого*.
//
// Вы все заходите внутрь и начинаете заказывать, но персонал вежливо
// сообщает, что их машина для мягкого мороженого сейчас сломана. Увидев
// разочарование на лицах эльфов, ты вздыхаешь и просишь отвёртку.
//
// Внутри машины — спутанный клубок проводов. Ты находишь основную плату
// и обнаруживаешь, что что-то повредило большую часть дорожек! Сторона
// со всеми компонентами, похоже, в порядке, поэтому ты быстро зарисовываешь
// повреждённую сторону (твой вход).
//
// Плата устроена необычно: всё выровнено по сетке. В каждой клетке сетки
// стоит один из следующих тайлов:
//
//   # — *препятствие*; через эту клетку не может проходить ни одна дорожка.
//   . — *повреждённая дорожка*. Дорожка здесь явно должна быть, но
//       непонятно, какой формы.
//   | — *вертикальная дорожка*. Соединяет клетки сверху и снизу.
//   - — *горизонтальная дорожка*. Соединяет клетки слева и справа.
//
// Последние четыре типа тайлов — *угловые дорожки*:
//
//   F соединяет клетку *снизу* и клетку *справа*.
//   7 соединяет клетку *снизу* и клетку *слева*.
//   L соединяет клетку *сверху* и клетку *справа*.
//   J соединяет клетку *сверху* и клетку *слева*.
//
// Каждая клетка на этой стороне платы должна быть либо препятствием, либо
// дорожкой; нужно лишь понять, какими должны быть повреждённые дорожки.
// К счастью, если удастся восстановить дорожки, в кафе есть принтер
// печатных плат, на котором можно напечатать новую плату.
//
// Непонятно почему, но на этой стороне платы дорожки всегда соединяются
// *ровно в двух направлениях*. (Например, Т-образных развилок нет.) Зная
// это, ты сможешь определить, какими должны быть некоторые из повреждённых
// дорожек!
//
// Например:
//
//   ...#..
//   ......
//   F...F.
//   L..7..
//   ......
//   ...#..
//
// На этой плате много повреждённых дорожек, но некоторые из них могут
// иметь лишь одну возможную форму. Например, левый верхний угол обязан
// быть F, потому что ни сверху, ни слева от него нет дорожки:
//
//   *F*..#..
//   ......
//   F...F.
//   L..7..
//   ......
//   ...#..
//
// Аналогично, повреждённая дорожка сразу слева от верхнего препятствия
// обязана быть 7, потому что не может соединяться ни с чем сверху и не
// может соединяться с препятствием:
//
//   F.*7*#..
//   ......
//   F...F.
//   L..7..
//   ......
//   ...#..
//
// Теперь информации достаточно, чтобы определить форму дорожки между
// ними: это должна быть -, потому что с ней уже соединяются две соседние
// дорожки:
//
//   F*-*7#..
//   ......
//   F...F.
//   L..7..
//   ......
//   ...#..
//
// Продолжая так дальше, определи форму как можно большего числа
// повреждённых дорожек. В этом примере получится вот что:
//
//   F-7#F7
//   L.....
//   F..JF.
//   L..7..
//   F.....
//   L-J#LJ
//
// Эльфы переживают, сколько времени займёт печать новой платы. Печать
// каждой дорожки занимает разное число микросекунд:
//
//   | печатается 2 микросекунды.
//   - печатается 3 микросекунды.
//   F печатается 5 микросекунд.
//   7 печатается 7 микросекунд.
//   L печатается 11 микросекунд.
//   J печатается 13 микросекунд.
//
// Однако это лишь *базовое* время печати; чтобы найти реальное время
// печати клетки, базовое время нужно умножить на *позиционный множитель*
// клетки. Позиционный множитель начинается с 1; он растёт на 1 за каждую
// клетку между этой клеткой и верхним краем платы и растёт на 1000 за
// каждую клетку между этой клеткой и левым краем платы.
//
// Так, время печати клетки в левом верхнем углу умножается на множитель 1
// (1 + 0 + 0), а время печати клетки в правом нижнем углу платы высотой
// 26 клеток и шириной 3 клетки умножается на множитель 2026
// (1 + 25 + 2000). (Если бы эта правая нижняя клетка была J, печать одной
// этой дорожки заняла бы 26338 микросекунд (13 * 2026).)
//
// Оценить, сколько времени займёт печать новой платы, можно, сложив время
// печати всех дорожек, известных на данный момент. (Не добавляй время за
// препятствия и за повреждённые дорожки, форму которых определить не
// удалось.) В примере выше, *если считать неповреждённые дорожки и
// дорожки, форму которых удалось однозначно определить*, общее время
// печати было бы *290521* микросекунд.
//
// Вот эта крошечная плата печаталась бы *50104* микросекунды:
//
//   F-7
//   |#|
//   L-J
//
// А на этой плате побольше много повреждённых дорожек:
//
//   ..........
//   .|.F..|...
//   ..|....-..
//   ...L.F-..J
//   L...#...-.
//   .....-...|
//   ..7#L..|..
//   |.........
//   ..||..-.-.
//   ..........
//
// После определения форм как можно большего числа дорожек получившаяся
// плата печаталась бы *1853455* микросекунд:
//
//   F7F-.....7
//   |||F..|L..
//   ..||FJL-..
//   ...LJF-..J
//   L..7#L..-7
//   F..JF-.F7|
//   |F7#L..|||
//   |||F...JLJ
//   ||||..---7
//   LJLJL----J
//
// Определи формы как можно большего числа повреждённых дорожек на плате
// машины для мягкого мороженого. *Сколько микросекунд займёт печать
// частично восстановленной платы со всеми дорожками, которые удалось
// определить?*
//
// --- Сказка, часть 2 ---
//
// Всё ещё непонятно, куда должны идти оставшиеся повреждённые дорожки,
// поэтому ты изучаешь компоненты на другой стороне платы. После
// внимательного осмотра (и как минимум одного случайного укола
// особенно острым кусочком провода) ты выясняешь, что машина будет
// работать, только если все дорожки на плате образуют одну связную цепь.
//
// Нужно определить форму каждой повреждённой дорожки на плате так, чтобы
// все дорожки образовали одну гигантскую замкнутую петлю. Снова рассмотрим,
// на чём остановился первый пример выше:
//
//   F-7#F7
//   L.....
//   F..JF.
//   L..7..
//   F.....
//   L-J#LJ
//
// Остальные повреждённые дорожки можно восстановить так, чтобы получилась
// одна замкнутая петля:
//
//   F-7#F7
//   L7|FJ|
//   FJLJFJ
//   L7F7L7
//   FJ|L7|
//   L-J#LJ
//
// Печать такой платы заняла бы 662985 микросекунд.
//
// Плату побольше из примера выше можно восстановить так:
//
//   F7F-7F7F-7
//   |||FJ||L7|
//   ||||FJL-J|
//   |LJLJF---J
//   L--7#L---7
//   F--JF-7F7|
//   |F7#L7||||
//   |||F7|LJLJ
//   |||||L---7
//   LJLJL----J
//
// Печать этой платы заняла бы 2663193 микросекунды.
//
// Выясни, как полностью восстановить каждую повреждённую дорожку на плате
// машины для мягкого мороженого. *Сколько микросекунд займёт её печать?*
//
// --- Кратко ---
//
// Вход: прямоугольная сетка из символов # . | - F 7 L J.
//   # — препятствие; . — дорожка неизвестной формы;
//   | - F 7 L J — дорожки известной формы (| верх-низ, - лево-право,
//   F низ-право, 7 низ-лево, L верх-право, J верх-лево).
//
// Каждая дорожка соединена ровно в двух направлениях, и соединения
// взаимны: если клетка соединена с соседом, то и сосед соединён с ней.
// За край платы и в препятствие соединений нет.
//
// Part 1: определить формы всех «.», которые однозначно следуют из этих
//         правил. Сумма по всем дорожкам известной формы (исходным и
//         определённым): базовое время × (1 + строка + 1000 × столбец),
//         строка и столбец с 0. Базовое время: | 2, - 3, F 5, 7 7, L 11,
//         J 13. Препятствия и неопределённые «.» не считаются.
//
// Part 2: определить формы всех «.» так, чтобы все дорожки платы (кроме
//         препятствий) образовали одну замкнутую петлю. Ответ — та же
//         сумма по всем клеткам-дорожкам полностью восстановленной платы.
//
// Примеры:
//   sample1.txt: Part 1: 290521,  Part 2: 662985
//   sample2.txt: Part 1: 50104,   Part 2: — (не дан; повреждённых клеток нет)
//   sample3.txt: Part 1: 1853455, Part 2: 2663193

public class Day9(Map<char> map)
{
    private static readonly Dictionary<char, long> baseTime = new()
    {
        { '|', 2 },
        { '-', 3 },
        { 'F', 5 },
        { '7', 7 },
        { 'L', 11 },
        { 'J', 13 },
    };

    private static readonly Dictionary<char, HashSet<V>> dirs = new()
    {
        { '|', [V.up, V.down] },
        { '-', [V.left, V.right] },
        { 'F', [V.down, V.right] },
        { '7', [V.down, V.left] },
        { 'L', [V.up, V.right] },
        { 'J', [V.up, V.left] },
    };

    private static (V, V)? GetDirKey(HashSet<V> d)
    {
        var a = d.OrderBy(v => v.X).ThenBy(v => v.Y).ToArray();
        if (a.Length == 0)
            return (V.Zero, V.Zero);
        if (a.Length == 2)
            return (a[0], a[1]);

        return null;
    }

    private static Dictionary<(V, V), char> byDirs = dirs
        .ToDictionary(x => GetDirKey(x.Value)!.Value, x => x.Key);

    private static char ByDirs(HashSet<V> ds)
    {
        var dirKey = GetDirKey(ds);
        return dirKey is null
            ? '.'
            : dirKey == (V.Zero, V.Zero)
                ? '#'
                : byDirs[dirKey.Value];
    }

    private static long Cost(HashSet<V> ds, V pos) => Cost(ByDirs(ds), pos);

    private static long Cost(char c, V pos)
    {
        // базовое время × (1 + строка + 1000 × столбец),
        var bt = baseTime.GetValueOrDefault(c, 0);
        var cost = bt * (1 + pos.Y + 1000 * pos.X);
        return cost;
    }

    public void Solve()
    {
        Part1().Out("Part 1: ");
        Part2().Out("Part 2: ");
    }

    private long Part1()
    {
        return 0;
        var connections = map.AllBut('.', '#')
            .ToDictionary(v => v, v => dirs[map[v]]);

        foreach (var v in map.All('#'))
            connections[v] = [];

        foreach (var v in map.All('.'))
            connections[v] = [.. V.area4.Where(d => map.Inside(v + d) && map[v + d] != '#')];

        var undef = connections.Where(x => x.Value.Count > 2).Select(x => x.Key).ToHashSet();
        while (true)
        {
            // Print();
            // Console.WriteLine();
            var fix = false;
            foreach (var v in undef.ToArray())
            {
                var ds = connections[v].Where(d => connections[v + d].Count == 2 && connections[v + d].Contains(-d)).ToArray();
                if (ds.Length == 2)
                {
                    connections[v] = [.. ds];
                    undef.Remove(v);
                    fix = true;
                }
                else
                {
                    ds = connections[v].Where(d => connections[v + d].Contains(-d)).ToArray();
                    if (ds.Length < connections[v].Count)
                    {
                        connections[v] = [.. ds];
                        fix = true;
                    }
                }
            }
            
            if (!fix)
                break;
        }
        
        Print();

        return connections
            .Where(x => x.Value.Count == 2)
            .Select(x => Cost(x.Value, x.Key))
            .Sum();

        void Print()
        {
            foreach (var row in map.Rows())
            {
                Console.WriteLine(string.Join("", row.Select(v => ByDirs(connections[v]))));
            }
        }
    }

    private long Part2()
    {
        var connections = map.AllBut('.', '#')
            .ToDictionary(v => v, v => dirs[map[v]]);

        foreach (var v in map.All('#'))
            connections[v] = [];

        foreach (var v in map.All('.'))
            connections[v] = [.. V.area4.Where(d => map.Inside(v + d) && map[v + d] != '#')];

        var undef = connections.Where(x => x.Value.Count > 2).Select(x => x.Key).ToHashSet();
        while (true)
        {
            var fix = false;
            foreach (var v in undef.ToArray())
            {
                var ds = connections[v].Where(d => connections[v + d].Count == 2 && connections[v + d].Contains(-d)).ToArray();
                if (ds.Length == 2)
                {
                    connections[v] = [.. ds];
                    undef.Remove(v);
                    fix = true;
                }
                else
                {
                    ds = connections[v].Where(d => connections[v + d].Contains(-d)).ToArray();
                    if (ds.Length < connections[v].Count)
                    {
                        if (ds.Length < 2)
                            throw new Exception("WTF?");
                        
                        connections[v] = [.. ds];
                        fix = true;
                    }
                }
            }
            
            if (!fix)
                break;
        }
        
        Print();

        var edges = connections
            .SelectMany(x => x.Value.Select(d => new HashSet<V>{x.Key, x.Key + d}))
            .Select(t => GetDirKey(t)!.Value)
            .Distinct()
            .ToArray();

        Dictionary<V, (V, V)[]> edgesByPos = edges
            .SelectMany(e => new[]
            {
                (v: e.Item1, e),
                (v: e.Item2, e),
            })
            .GroupBy(x => x.v)
            .ToDictionary(x => x.Key, x => x.Select(v => v.e).ToArray());

        Dictionary<(V, V), int> states = edges.ToDictionary(x => x, _ => 0);
        var unkEdges = edges.ToHashSet();

        while (true)
        {
            var prevUnk = unkEdges.Count;
            Console.WriteLine("S:" + unkEdges.Count);
            
            foreach (var e in unkEdges.ToArray())
            foreach (var v in new[]{e.Item1, e.Item2})
            {
                var es = edgesByPos[v];
                if (es.Count(ee => states[ee] <= 1) == 2)
                {
                    foreach (var ee in es)
                    {
                        states[ee] = 1;
                        unkEdges.Remove(ee);
                    }
                }
            }
            Console.WriteLine("S1:" + unkEdges.Count);


            foreach (var e in unkEdges.ToArray())
            foreach (var v in new[]{e.Item1, e.Item2})
            {
                var es = edgesByPos[v];
                if (es.Count(ee => states[ee] == 1) == 2)
                {
                    foreach (var ee in es)
                    {
                        if (states[ee] == 0)
                        { 
                            states[ee] = 2;
                            unkEdges.Remove(ee);
                        }
                    }
                }
            }
            Console.WriteLine("S2:" + unkEdges.Count);


            foreach (var e in unkEdges.ToArray())
            {
                var startV = e.Item1;
                var edgeCount = 0;

                var cur = e;
                var curV = startV;
                var cycle = false;
                while (true)
                {
                    var nextV = cur.Item1 == curV ? cur.Item2 : cur.Item1;
                    if (nextV == startV)
                    {
                        cycle = true;
                        break;
                    }
                    edgeCount++;

                    var nextIncluded = edgesByPos[nextV].Where(ne => ne != cur && states[ne] == 1).ToArray();
                    if (nextIncluded.Length == 0)
                        break;

                    if (nextIncluded.Length == 1)
                    {
                        cur = nextIncluded[0];
                        curV = nextV;
                        continue;
                    }

                    throw new Exception("WTF???");
                }

                if (cycle && edgeCount != edges.Length)
                {
                    states[e] = 2;
                    unkEdges.Remove(e);
                }
            }

            Console.WriteLine("S3:" + unkEdges.Count);
            
            foreach (var e in unkEdges.ToArray())
            {
                if (states[e] != 0)
                    continue;
                
                states[e] = 2;
                var brs = FindBridges();
                if (brs.Count <= 0)
                    states[e] = 0;
                else
                {
                    states[e] = 1;
                    unkEdges.Remove(e);
                    foreach (var br in brs)
                    {
                        states[br] = 1;
                        unkEdges.Remove(br);
                    }
                }

                List<(V, V)> FindBridges()
                {
                    var tin = new Dictionary<V, long>();
                    var low = new Dictionary<V, long>();
                    var bridges = new List<(V, V)>();
                    var timer = 0;
                    
                    foreach (var v in edgesByPos.Keys)
                    {
                        if (!tin.ContainsKey(v))
                            Dfs(v, null);
                    }

                    return bridges;
                    
                    void Dfs(V v, V? parent)
                    {
                        tin[v] = low[v] = timer;
                        timer++;

                        foreach (var ne in edgesByPos[v])
                        {
                            if (states[ne] == 2)
                                continue;
                            
                            var u = ne.Item1 == v ? ne.Item2 : ne.Item1;
                            if (u == parent)
                                continue;

                            if (tin.ContainsKey(u))
                                low[v] = Math.Min(low[v], tin[u]);
                            else
                            {
                                Dfs(u, v);
                                low[v] = Math.Min(low[v], low[u]);
                                if (low[u] > tin[v])
                                    bridges.Add(ne);
                            }
                        }
                    }
                }

                /*
                 def find_bridges(graph):
                   n = len(graph)
                   tin = [-1] * n
                   low = [-1] * n
                   bridges = []
                   timer = 0

                   def dfs(v, parent):
                       nonlocal timer

                       tin[v] = low[v] = timer
                       timer += 1

                       for u in graph[v]:
                           if u == parent:
                               continue

                           if tin[u] != -1:
                               low[v] = min(low[v], tin[u])
                           else:
                               dfs(u, v)
                               low[v] = min(low[v], low[u])

                               if low[u] > tin[v]:
                                   bridges.append((v, u))

                   for v in range(n):
                       if tin[v] == -1:
                           dfs(v, -1)

                   return bridges
                 *
                 */
                
            }

            Console.WriteLine("S4:" + unkEdges.Count);

            if (prevUnk == unkEdges.Count)
                break;
        }

        if (unkEdges.Count != 0)
            throw new Exception("WTF???");

        foreach (var (v, es) in edgesByPos.ToArray())
        {
            connections[v] = [.. es.Where(t => states[t] == 1).Select(t => t.Item1 == v ? t.Item2 - t.Item1 : t.Item1 - t.Item2)];
        }
        
        Print();

        return connections
            .Where(x => x.Value.Count == 2)
            .Select(x => Cost(x.Value, x.Key))
            .Sum();

        void Print()
        {
            foreach (var row in map.Rows()) 
                Console.WriteLine(string.Join("", row.Select(v => ByDirs(connections[v]))));

            Console.WriteLine();
        }
    }
}
