using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using aoc.Lib;
using aoc.ParseLib.Attributes;

namespace aoc.aoc2026.day11;

// Day 11: Sprawling Warehouse (Бескрайний склад)
//
// --- Сказка, часть 1 ---
//
// Эльфы останавливают поезд у огромного склада, который, кажется, тянется
// бесконечно. Из-за близости к комплексу Северного полюса здесь
// подготовлено великое множество полезных вещей. Сегодня эльфам нужно
// лишь забрать официальный бумажный экземпляр числа *пи* Северного полюса.
//
// Вы все заходите внутрь и находите дежурного управляющего складом. Он
// объясняет, что недавно из-за непогоды рядом упало дерево и оборвало
// линии электропередачи склада. Хотя линии удалось починить, короткое
// отключение электричества дало одной из эльфиек возможность прогуляться,
// и во время прогулки она нашла особенно классный камень. Когда она
// принесла камень обратно, другой эльф слишком им восхитился и напугал
// ещё одного эльфа на другом конце склада, а тот пролил кофе на
// единственный компьютер, достаточно старый, чтобы запускать складскую
// логистическую программу, которая отслеживает, где лежат вещи.
//
// У них есть резервная копия логистической программы (твой вход), но нет
// компьютера, на котором её запустить. К счастью, управляющий *помнит*,
// что *официальный бумажный экземпляр пи Северного полюса* — это предмет
// номер *2026*. Достаточно подать этот номер на вход программы, чтобы
// узнать, где лежит пи.
//
// Логистическая программа работает на компьютере с единственным регистром,
// который называется *аккумулятор*, или сокращённо acc. Программа
// написана на простом, но необычном языке ассемблера, в котором всего
// две инструкции:
//
//   acc = acc + X — берёт текущее значение аккумулятора, прибавляет
//                   к нему X и записывает результат обратно в аккумулятор.
//   acc = X - acc — берёт значение X, вычитает из него значение
//                   аккумулятора и записывает результат в аккумулятор.
//
// Так, если в аккумуляторе 11, инструкция acc = acc + -3 изменит его
// значение на 8. После этого инструкция acc = 93 - acc изменит его на 85.
//
// К любой инструкции может быть добавлено одно условие, которое пишется
// после инструкции. Условие бывает двух видов:
//
//   ... if acc < Y — инструкция выполняется, только если значение
//                    аккумулятора меньше Y.
//   ... if acc > Y — инструкция выполняется, только если значение
//                    аккумулятора больше Y.
//
// Так, если аккумулятор начинается со значения 90, выполнение инструкции
// acc = acc + 10 if acc < 100 изменит его на 100. Если выполнить ту же
// инструкцию второй раз, она ничего не сделает, и в аккумуляторе
// останется 100.
//
// Например, пусть логистическая программа такая:
//
//   acc = acc + 48 if acc < 460
//   acc = 1538 - acc
//   acc = 2109 - acc if acc > 1055
//   acc = acc + 513
//   acc = acc + -8 if acc > 1554
//   acc = 3937 - acc
//   acc = 4773 - acc if acc > 2385
//   acc = acc + 1 if acc > 2380
//   acc = 4765 - acc if acc < 2382
//   acc = acc + -1 if acc < 2384
//   acc = 4769 - acc if acc < 2385
//   acc = acc + -359
//
// Чтобы запустить программу, запиши в аккумулятор номер предмета, который
// нужно найти, — 2026. Затем выполни все инструкции сверху вниз. После
// этого в аккумуляторе окажется ID места, где хранится предмет.
//
// В примере выше запуск программы на предмете номер 2026 даёт ID места
// *3545*.
//
// *Какой ID места выдаёт логистическая программа для предмета номер 2026?*
//
// --- Сказка, часть 2 ---
//
// Вы с остальными эльфами отправляетесь в найденное место. Однако вместо
// официального бумажного экземпляра пи Северного полюса там лежит только
// книга под названием «Руководство по эксплуатации складской
// логистической программы».
//
// Согласно руководству, кто-то неправильно запомнил, что на самом деле
// делает логистическая программа. Она не принимает номер предмета и не
// возвращает ID его места, а наоборот: принимает ID места и возвращает
// номер предмета, который там лежит.
//
// ID мест — целые числа, но больше на них нет никаких ограничений; они
// могут быть даже отрицательными! Эльфам нужен полный бумажный экземпляр
// пи, и они не могут позволить себе пропустить ни одной части, поэтому
// нужно найти *все* ID мест, которые дают номер предмета бумажного
// экземпляра, 2026.
//
// В примере выше ровно 40 ID мест дают номер предмета 2026:
//
//   412, 415, 416, 421, 422, 423, 424, 429, 430, 433, 438, 441, 442, 447,
//   448, 449, 450, 455, 456, 459, 460, 463, 464, 469, 470, 471, 472, 477,
//   478, 481, 486, 489, 490, 495, 496, 497, 498, 503, 504, 507
//
// *Сколько ID мест дают номер предмета 2026?*
//
// --- Кратко ---
//
// Вход: программа — строки вида
//   acc = acc + X [if acc < Y | if acc > Y]
//   acc = X - acc [if acc < Y | if acc > Y]
// X и Y — целые числа (X может быть отрицательным). Условие необязательно;
// если оно есть и не выполнено, строка пропускается.
//
// Part 1: acc = 2026, выполнить все строки сверху вниз по одному разу.
//         Ответ — значение acc в конце.
//
// Part 2: найти все целые начальные значения acc (любые, в том числе
//         отрицательные), при которых после выполнения всей программы
//         acc = 2026. Ответ — их количество.
//
// Пример (sample.txt):
//   Part 1: 3545
//   Part 2: 40 (412, 415, 416, ..., 504, 507 — полный список выше)
using Op = (long mul, long add);

public class Day11(Day11.Instruction[] program)
{
    private static readonly R infinite = new R(-long.MaxValue / 4, long.MaxValue / 2);

    private static long PositiveInfinity = infinite.EndInclusive;
    private static long NegativeInfinity = infinite.Start;

    static bool IsPositiveInfinity(long v) => v >= PositiveInfinity;
    static bool IsNegativeInfinity(long v) => v <= NegativeInfinity;
    static bool IsInfinity(long v) => IsNegativeInfinity(v) || IsPositiveInfinity(v);

    public abstract record Instruction(long X, Condition If)
    {
        public long Eval(long acc) => If.IsTrue(acc) ? DoEval(acc) : acc;
        protected abstract long DoEval(long acc);
    }

    [Template(@"^acc = acc \+ (?<X>-?\d+)(?<If>.*)$", IsRegex = true)]
    public record Add(long X, Condition If) : Instruction(X, If)
    {
        protected override long DoEval(long acc) => IsInfinity(acc) ? acc : acc + X;

        public override string ToString() => $"acc = acc + {X}{If}";
    }

    [Template(@"^acc = (?<X>-?\d+) - acc(?<If>.*)$", IsRegex = true)]
    public record Sub(long X, Condition If) : Instruction(X, If)
    {
        protected override long DoEval(long acc) =>
            IsNegativeInfinity(acc)
                ? PositiveInfinity
                : IsPositiveInfinity(acc)
                    ? NegativeInfinity
                    : X - acc;

        public override string ToString() => $"acc = {X} - acc{If}";
    }

    public abstract record Condition
    {
        public abstract bool IsTrue(long acc);
    };

    [Template("")]
    public record Always : Condition
    {
        public override bool IsTrue(long acc) => true;

        public override string ToString() => "";
    }

    [Template(" if acc < {Y}")]
    public record Less(long Y) : Condition
    {
        public override bool IsTrue(long acc) => acc < Y;

        public override string ToString() => $" if acc < {Y}";
    }

    [Template(" if acc > {Y}")]
    public record Greater(long Y) : Condition
    {
        public override bool IsTrue(long acc) => acc > Y;

        public override string ToString() => $" if acc > {Y}";
    }

    public void Solve()
    {
        Part1().Out("Part 1: ");
        Part2().Out("Part 2: ");
    }

    private long Part1()
    {
        var acc = 2026L;
        foreach (var instruction in program)
        {
            var next = instruction.Eval(acc);
            acc = next;
        }

        return acc;
    }

    private (Dictionary<Op, (Instruction prog, List<R> ranges)> intermediate, List<(R range, List<Instruction> prog)> rangeToProgs) CalcRangeToProgsAt(
        int pointer,
        // int? startFromPointer = null,
        // Dictionary<Op, (Instruction prog, List<R> ranges)>? startFrom = null,
        Dictionary<int, List<long>>? valuesAt = null
    )
    {
        Instruction Combine(Instruction a, Instruction b)
        {
            if (a is Add add1)
            {
                if (b is Add add2)
                {
                    // acc = acc + X1
                    // acc = acc + X2
                    // =>
                    // acc = acc + (X1 + X2)
                    return new Add(add1.X + add2.X, new Always());
                }

                if (b is Sub sub2)
                {
                    // acc = acc + X1
                    // acc = X2 - acc
                    // =>
                    // acc = X2 - (acc + X1) = (X2 - X1) - acc
                    return new Sub(sub2.X - add1.X, new Always());
                }

                throw new Exception("WTF???");
            }

            if (a is Sub sub1)
            {
                if (b is Add add2)
                {
                    // acc = X1 - acc
                    // acc = acc + X2
                    // =>
                    // acc = X1 - acc + X2 = (X1 + X2) - acc
                    return new Sub(sub1.X + add2.X, new Always());
                }

                if (b is Sub sub2)
                {
                    // acc = X1 - acc
                    // acc = X2 - acc
                    // =>
                    // acc = X2 - (X1 - acc) = acc + (X2 - X1)
                    return new Add(sub2.X - sub1.X, new Always());
                }

                throw new Exception("WTF???");
            }

            throw new Exception("WTF???");
        }

        Condition Before(Condition after, Instruction a)
        {
            if (after is Always)
                return after;

            if (after is Less less)
            {
                if (a is Add add)
                {
                    // T = S + X
                    // T < Y
                    // => 
                    // S + X < Y
                    // S < Y - X

                    return new Less(less.Y - add.X);
                }

                if (a is Sub sub)
                {
                    // T = X - S
                    // T < Y
                    // =>
                    // X - S < Y
                    // S > X - Y

                    return new Greater(sub.X - less.Y);
                }

                throw new Exception("WTF???");
            }

            if (after is Greater greater)
            {
                if (a is Add add)
                {
                    // T = S + X
                    // T > Y
                    // => 
                    // S + X > Y
                    // S > Y - X

                    return new Greater(greater.Y - add.X);
                }

                if (a is Sub sub)
                {
                    // T = X - S
                    // T > Y
                    // =>
                    // X - S > Y
                    // S < X - Y

                    return new Less(sub.X - greater.Y);
                }

                throw new Exception("WTF???");
            }

            throw new Exception("WTF???");
        }

        R GetRange(Condition cond)
        {
            return cond switch
            {
                Always => infinite,
                Greater greater => R.FromStartEnd(greater.Y + 1, infinite.End),
                Less less => R.FromStartEnd(infinite.Start, less.Y),
                _ => throw new ArgumentOutOfRangeException(nameof(cond))
            };
        }

        (List<R> truePart, List<R> falsePart) ApplyTrueFalse(List<R> ranges, Condition cond)
        {
            if (cond is Always)
                return (ranges, []);

            if (cond is Less less)
                return (Apply(ranges, cond), Apply(ranges, new Greater(less.Y - 1)));

            if (cond is Greater greater)
                return (Apply(ranges, cond), Apply(ranges, new Less(greater.Y + 1)));

            throw new Exception("WTF???");
        }

        List<R> Apply(List<R> ranges, Condition cond)
        {
            switch (cond)
            {
                case Always:
                    return ranges;
                case Greater greater:
                    var s1 = Alg.BinarySearchLowerBound(0, ranges.Count, i => ranges[i].EndInclusive > greater.Y);
                    var res1 = ranges[s1..];
                    if (res1.Count > 0)
                        res1[0] = res1[0].IntersectWith(GetRange(cond));
                    return res1;
                case Less less:
                    var s2 = Alg.BinarySearchLowerBound(0, ranges.Count, i => ranges[i].Start >= less.Y);
                    var res2 = ranges[..s2];
                    if (res2.Count > 0)
                        res2[^1] = res2[^1].IntersectWith(GetRange(cond));
                    return res2;
                default:
                    throw new ArgumentOutOfRangeException(nameof(cond));
            }
        }

        IEnumerable<(Instruction prog, List<R> ranges)> GetNexts((Instruction prog, List<R> ranges) prev, Instruction next)
        {
            var before = Before(next.If, prev.prog);
            var (truePart, falsePart) = ApplyTrueFalse(prev.ranges, before);
            if (truePart.Count > 0)
            {
                var combined = Combine(prev.prog, next);
                yield return (combined, truePart);
            }

            if (falsePart.Count > 0)
                yield return (prev.prog, falsePart);
        }

        (Instruction prog, List<R> ranges) startProg = (new Add(0, new Always()), [infinite]);

        // var programs = startFrom ?? new Dictionary<Op, (Instruction prog, List<R> ranges)>
        var programs = new Dictionary<Op, (Instruction prog, List<R> ranges)>
        {
            { GetOp(startProg.prog), startProg }
        };

        // for (var i = startFromPointer ?? 0; i < program.Length; i++)
        for (var i = 0; i < program.Length; i++)
        {
            Console.WriteLine($"Programs {i}: {programs.Count}");

            if (valuesAt is not null && valuesAt.TryGetValue(i, out var vv))
            {
                var list = programs.Values
                    .SelectMany(x => x.ranges.Select(r => (r, x.prog)))
                    .Select(x =>
                        {
                            var a = x.prog.Eval(x.r.Start);
                            var b = x.prog.Eval(x.r.EndInclusive);
                            return x with { r = R.FromStartEndInclusive(Math.Min(a, b), Math.Max(a, b)) };
                        }
                    )
                    .OrderBy(x => x.r.Start)
                    .ThenBy(x => x.r.End)
                    .ToList();

                var rangeToProgs = R.SplitAll(list, x => x.r).Select(x => (x.range, x.item.Select(t => t.prog).DistinctBy(GetOp).ToList())).ToList();
                var vi = 0;
                var ri = 0;
                List<(R range, List<Instruction> prog)> stored = new();

                while (vi < vv.Count && ri < rangeToProgs.Count)
                {
                    if (vv[vi] < rangeToProgs[ri].range.Start)
                    {
                        vi++;
                        continue;
                    }

                    if (vv[vi] > rangeToProgs[ri].range.EndInclusive)
                    {
                        ri++;
                        continue;
                    }

                    stored.Add(rangeToProgs[ri]);
                    while (vi < vv.Count && vv[vi] <= rangeToProgs[ri].range.EndInclusive)
                        vi++;
                }

                var storeOps = stored.SelectMany(x => x.prog).Select(GetOp).ToHashSet();
                Console.WriteLine($"Before ranges: {rangeToProgs.Count}");
                Console.WriteLine($"Stored ops: {storeOps.Count}");
                Console.WriteLine($"Stored ranges: {stored.Count}");
                var storedRanges = stored.Select(x => x.range).ToList();

                programs = programs
                    .Where(x => storeOps.Contains(x.Key))
                    .Select(x => (x.Key, Value: x.Value with { ranges = [.. x.Value.ranges.SelectMany(r => storedRanges.Select(sr => sr.IntersectWith(r))).Where(r => !r.IsEmpty)] }))
                    .Where(x => x.Value.ranges.Count > 0)
                    .ToDictionary(x => x.Key, x => x.Value);

                // programs = programs.Where(x => storeOps.Contains(x.Key)).ToDictionary();
                Console.WriteLine($" -> Programs {i}: {programs.Count}");
            }

            if (i == pointer)
            {
                var list = programs.Values
                    .SelectMany(x => x.ranges.Select(r => (r, x.prog)))
                    .Select(x =>
                        {
                            var a = x.prog.Eval(x.r.Start);
                            var b = x.prog.Eval(x.r.EndInclusive);
                            return x with { r = R.FromStartEndInclusive(Math.Min(a, b), Math.Max(a, b)) };
                        }
                    )
                    .OrderBy(x => x.r.Start)
                    .ThenBy(x => x.r.End)
                    .ToList();

                return (programs, [.. R.SplitAll(list, x => x.r).Select(x => (x.range, x.item.Select(t => t.prog).DistinctBy(GetOp).ToList()))]);
            }

            var nextPrograms = new Dictionary<Op, (Instruction prog, List<R> ranges)>();
            foreach (var prev in programs.Values)
            {
                foreach (var (nextProg, nextRanges) in GetNexts(prev, program[i]))
                {
                    var nextKey = GetOp(nextProg);
                    if (!nextPrograms.TryGetValue(nextKey, out var existing))
                        nextPrograms.Add(nextKey, (nextProg, nextRanges));
                    else
                        nextPrograms[nextKey] = (nextProg, [.. R.UnionMergedOrderedByStart(existing.ranges, nextRanges)]);
                }
            }

            programs = nextPrograms;
        }

        throw new Exception("WTF???");
    }

    private Dictionary<int, List<long>> CalcPossibleValuesAt(int pointer)
    {
        var res = new Dictionary<int, List<long>>();
        res[program.Length] = [2026];

        var results = new HashSet<long> { 2026 };

        for (var i = program.Length - 1; i >= 0; i--)
        {
            Console.WriteLine($"Values {i}: {results.Count}");

            var instruction = program[i];
            var nextResults = new HashSet<long>();
            foreach (var target in results)
            {
                var source = instruction switch
                {
                    Add add => target - add.X,
                    Sub sub => sub.X - target,
                    _ => throw new ArgumentOutOfRangeException()
                };
                if (instruction.If.IsTrue(source))
                    nextResults.Add(source);
                if (!instruction.If.IsTrue(target))
                    nextResults.Add(target);
            }

            results = nextResults;
            res[i] = [.. results.Order()];

            if (i == pointer)
                return res;
        }

        throw new Exception("WTF???");
    }

    Op GetOp(Instruction prog) => prog switch
    {
        Add add => (1, add.X),
        Sub sub => (-1, sub.X),
        _ => throw new ArgumentOutOfRangeException(nameof(prog))
    };

    Op Combine(Op a, Op b) => (a.mul * b.mul, b.mul * a.add + b.add);

    private long Part2()
    {
        // CalcPossibleValuesAt(0);
        // return 0;

        var splitAt = program.Length < 50 ? 5 : 97;
        var valuesAt = CalcPossibleValuesAt(splitAt);
        var rangeToProgAt = CalcRangeToProgsAt(splitAt);
        // var rangeToProgAt = CalcRangeToProgsAt(program.Length - 1, valuesAt);

        // var rangeToProgAt2 = CalcRangeToProgsAt(program.Length - 1, splitAt, rangeToProgAt.intermediate, valuesAt);


        // rangeToProgAt = CalcRangeToProgsAt(splitAt);
        // valuesAt = CalcPossibleValuesAt(splitAt);

        var vi = 0;
        var ri = 0;
        // List<(R range, List<Instruction> prog)> stored = new();
        var vv = valuesAt[splitAt];
        // var results = new HashSet<long>();

        var result = 0L;
        while (vi < vv.Count && ri < rangeToProgAt.rangeToProgs.Count)
        {
            Console.WriteLine($"{vi}/{vv.Count} --- {ri}/{rangeToProgAt.rangeToProgs.Count}");
            if (vv[vi] < rangeToProgAt.rangeToProgs[ri].range.Start)
            {
                vi++;
                continue;
            }

            if (vv[vi] > rangeToProgAt.rangeToProgs[ri].range.EndInclusive)
            {
                ri++;
                continue;
            }

            while (vi < vv.Count && vv[vi] <= rangeToProgAt.rangeToProgs[ri].range.EndInclusive)
            {
                result += rangeToProgAt.rangeToProgs[ri].prog.Count;
                // foreach (var pr in rangeToProgAt.rangeToProgs[ri].prog)
                // {
                //     var prog = Invert(pr);
                //     results.Add(prog.Eval(vv[vi]));
                // }
                vi++;
            }
        }
        return result;
        
        // var vi = 0;
        // var ri = 0;
        // List<(R range, List<Instruction> prog)> stored = new();
        // var vv = valuesAt[splitAt];
        //
        // while (vi < vv.Count && ri < rangeToProgAt.rangeToProgs.Count)
        // {
        //     if (vv[vi] < rangeToProgAt.rangeToProgs[ri].range.Start)
        //     {
        //         vi++;
        //         continue;
        //     }
        //
        //     if (vv[vi] > rangeToProgAt.rangeToProgs[ri].range.EndInclusive)
        //     {
        //         ri++;
        //         continue;
        //     }
        //
        //     stored.Add(rangeToProgAt.rangeToProgs[ri]);
        //     while (vi < vv.Count && vv[vi] <= rangeToProgAt.rangeToProgs[ri].range.EndInclusive)
        //         vi++;
        // }

        
        // var results = new HashSet<long>();
        
        // for (var index = 0; index < valuesAt[program.Length - 1].Count; index++)
        // {
        //     // if (index % 1000 == 0)
        //     // Console.WriteLine($"{index}/{valuesAt.Count}");
        //     var v = valuesAt[program.Length - 1][index];
        //     var ri = Alg.BinarySearchLowerBound(0, rangeToProgAt.rangeToProgs.Count, i => rangeToProgAt.rangeToProgs[i].range.EndInclusive >= v);
        //     if (ri == rangeToProgAt.rangeToProgs.Count)
        //         continue;
        //     if (rangeToProgAt.rangeToProgs[ri].range.Start > v)
        //         continue;
        //
        //     Console.WriteLine($"{index}/{valuesAt[program.Length - 1].Count} -> {rangeToProgAt.rangeToProgs[ri].prog.Count}");
        //
        //     foreach (var pr in rangeToProgAt.rangeToProgs[ri].prog)
        //     {
        //         var prog = Invert(pr);
        //         results.Add(prog.Eval(v));
        //     }
        // }
        //
        // return results.Count;

        // Console.WriteLine(rangeToProgAt.rangeToProgs.Count);
        // Console.WriteLine(stored.Count);
        // Console.WriteLine(stored.SelectMany(x => x.prog.Select(GetOp)).Distinct().Count());
        //
        // var storeOps = stored.SelectMany(x => x.prog).Select(GetOp).ToHashSet();
        //
        // var neInter = rangeToProgAt.intermediate.Where(x => storeOps.Contains(x.Key)).ToDictionary();
        // rangeToProgAt = CalcRangeToProgsAt(program.Length - 1, splitAt, neInter, valuesAt);

        // return 0;


        // var results = new HashSet<long>();
        // for (var index = 0; index < valuesAt[program.Length - 1].Count; index++)
        // {
        //     // if (index % 1000 == 0)
        //     // Console.WriteLine($"{index}/{valuesAt.Count}");
        //     var v = valuesAt[program.Length - 1][index];
        //     var ri = Alg.BinarySearchLowerBound(0, rangeToProgAt.rangeToProgs.Count, i => rangeToProgAt.rangeToProgs[i].range.EndInclusive >= v);
        //     if (ri == rangeToProgAt.rangeToProgs.Count)
        //         continue;
        //     if (rangeToProgAt.rangeToProgs[ri].range.Start > v)
        //         continue;
        //
        //     Console.WriteLine($"{index}/{valuesAt[program.Length - 1].Count} -> {rangeToProgAt.rangeToProgs[ri].prog.Count}");
        //
        //     foreach (var pr in rangeToProgAt.rangeToProgs[ri].prog)
        //     {
        //         var prog = Invert(pr);
        //         results.Add(prog.Eval(v));
        //     }
        // }
        //
        // return results.Count;


        Instruction Invert(Instruction a)
        {
            if (a is Add add)
            {
                // T = S + X
                // S = T - X
                return new Add(-add.X, new Always());
            }

            // T = X - S
            // S = X - T
            return a;
        }
    }

    // private long Part2x()
    // {
    //     Instruction Combine(Instruction a, Instruction b)
    //     {
    //         if (a is Add add1)
    //         {
    //             if (b is Add add2)
    //             {
    //                 // acc = acc + X1
    //                 // acc = acc + X2
    //                 // =>
    //                 // acc = acc + (X1 + X2)
    //                 return new Add(add1.X + add2.X, new Always());
    //             }
    //
    //             if (b is Sub sub2)
    //             {
    //                 // acc = acc + X1
    //                 // acc = X2 - acc
    //                 // =>
    //                 // acc = X2 - (acc + X1) = (X2 - X1) - acc
    //                 return new Sub(sub2.X - add1.X, new Always());
    //             }
    //
    //             throw new Exception("WTF???");
    //         }
    //
    //         if (a is Sub sub1)
    //         {
    //             if (b is Add add2)
    //             {
    //                 // acc = X1 - acc
    //                 // acc = acc + X2
    //                 // =>
    //                 // acc = X1 - acc + X2 = (X1 + X2) - acc
    //                 return new Sub(sub1.X + add2.X, new Always());
    //             }
    //
    //             if (b is Sub sub2)
    //             {
    //                 // acc = X1 - acc
    //                 // acc = X2 - acc
    //                 // =>
    //                 // acc = X2 - (X1 - acc) = acc + (X2 - X1)
    //                 return new Add(sub2.X - sub1.X, new Always());
    //             }
    //
    //             throw new Exception("WTF???");
    //         }
    //
    //         throw new Exception("WTF???");
    //     }
    //
    //     Instruction Invert(Instruction a)
    //     {
    //         if (a is Add add)
    //         {
    //             // T = S + X
    //             // S = T - X
    //             return new Add(-add.X, new Always());
    //         }
    //
    //         // T = X - S
    //         // S = X - T
    //         return a;
    //     }
    //
    //     Condition Before(Condition after, Instruction a)
    //     {
    //         if (after is Always)
    //             return after;
    //
    //         if (after is Less less)
    //         {
    //             if (a is Add add)
    //             {
    //                 // T = S + X
    //                 // T < Y
    //                 // => 
    //                 // S + X < Y
    //                 // S < Y - X
    //
    //                 return new Less(less.Y - add.X);
    //             }
    //
    //             if (a is Sub sub)
    //             {
    //                 // T = X - S
    //                 // T < Y
    //                 // =>
    //                 // X - S < Y
    //                 // S > X - Y
    //
    //                 return new Greater(sub.X - less.Y);
    //             }
    //
    //             throw new Exception("WTF???");
    //         }
    //
    //         if (after is Greater greater)
    //         {
    //             if (a is Add add)
    //             {
    //                 // T = S + X
    //                 // T > Y
    //                 // => 
    //                 // S + X > Y
    //                 // S > Y - X
    //
    //                 return new Greater(greater.Y - add.X);
    //             }
    //
    //             if (a is Sub sub)
    //             {
    //                 // T = X - S
    //                 // T > Y
    //                 // =>
    //                 // X - S > Y
    //                 // S < X - Y
    //
    //                 return new Less(sub.X - greater.Y);
    //             }
    //
    //             throw new Exception("WTF???");
    //         }
    //
    //         throw new Exception("WTF???");
    //     }
    //
    //     R Infinite = new R(-long.MaxValue / 4, long.MaxValue / 2);
    //
    //     R GetRange(Condition cond)
    //     {
    //         return cond switch
    //         {
    //             Always => Infinite,
    //             Greater greater => R.FromStartEnd(greater.Y + 1, Infinite.End),
    //             Less less => R.FromStartEnd(Infinite.Start, less.Y),
    //             _ => throw new ArgumentOutOfRangeException(nameof(cond))
    //         };
    //     }
    //
    //     (List<R> truePart, List<R> falsePart) ApplyTrueFalse(List<R> ranges, Condition cond)
    //     {
    //         if (cond is Always)
    //             return (ranges, []);
    //
    //         if (cond is Less less)
    //             return (Apply(ranges, cond), Apply(ranges, new Greater(less.Y - 1)));
    //
    //         if (cond is Greater greater)
    //             return (Apply(ranges, cond), Apply(ranges, new Less(greater.Y + 1)));
    //
    //         throw new Exception("WTF???");
    //     }
    //
    //     List<R> Apply(List<R> ranges, Condition cond)
    //     {
    //         switch (cond)
    //         {
    //             case Always:
    //                 return ranges;
    //             case Greater greater:
    //                 var s1 = Alg.BinarySearchLowerBound(0, ranges.Count, i => ranges[i].EndInclusive > greater.Y);
    //                 var res1 = ranges[s1..];
    //                 if (res1.Count > 0)
    //                     res1[0] = res1[0].IntersectWith(GetRange(cond));
    //                 return res1;
    //             case Less less:
    //                 var s2 = Alg.BinarySearchLowerBound(0, ranges.Count, i => ranges[i].Start >= less.Y);
    //                 var res2 = ranges[..s2];
    //                 if (res2.Count > 0)
    //                     res2[^1] = res2[^1].IntersectWith(GetRange(cond));
    //                 return res2;
    //             default:
    //                 throw new ArgumentOutOfRangeException(nameof(cond));
    //         }
    //     }
    //
    //     IEnumerable<(Instruction prog, List<R> ranges)> GetNexts((Instruction prog, List<R> ranges) prev, Instruction next)
    //     {
    //         var before = Before(next.If, prev.prog);
    //         var (truePart, falsePart) = ApplyTrueFalse(prev.ranges, before);
    //         if (truePart.Count > 0)
    //         {
    //             var combined = Combine(prev.prog, next);
    //             yield return (combined, truePart);
    //         }
    //
    //         if (falsePart.Count > 0)
    //             yield return (prev.prog, falsePart);
    //     }
    //
    //     (bool, long) GetKey(Instruction prog) => (prog is Add, prog.X);
    //
    //     var programs = new Dictionary<(bool, long), (Instruction prog, List<R> ranges)>();
    //     (Instruction prog, List<R> ranges) startProg = (new Add(0, new Always()), [Infinite]);
    //     programs.Add(GetKey(startProg.prog), startProg);
    //
    //     for (var i = 0; i < program.Length; i++)
    //     {
    //         Console.WriteLine($"{i}: {program[i]} === {programs.Count}");
    //
    //         var nextPrograms = new Dictionary<(bool, long), (Instruction prog, List<R> ranges)>();
    //         foreach (var prev in programs.Values)
    //         {
    //             foreach (var (nextProg, nextRanges) in GetNexts(prev, program[i]))
    //             {
    //                 var nextKey = GetKey(nextProg);
    //                 if (!nextPrograms.TryGetValue(nextKey, out var existing))
    //                     nextPrograms.Add(nextKey, (nextProg, nextRanges));
    //                 else
    //                     nextPrograms[nextKey] = (nextProg, [.. R.UnionMergedOrderedByStart(existing.ranges, nextRanges)]);
    //             }
    //         }
    //
    //         programs = nextPrograms;
    //     }
    //
    //     var result = 0;
    //     foreach (var (prog, ranges) in programs.Values)
    //     {
    //         var inverted = Invert(prog);
    //         var startPoint = inverted.Eval(2026);
    //         if (ranges.Any(r => r.Contains(startPoint)))
    //         {
    //             Console.WriteLine(startPoint);
    //             result++;
    //         }
    //     }
    //
    //     return result;
    //     //
    //     // var results = new HashSet<long> { 2026 };
    //     //
    //     // for (var i = program.Length - 1; i >= 0; i--)
    //     // {
    //     //     Console.WriteLine($"{i}: {program[i]} - {results.Count}");
    //     //     
    //     //     var instruction = program[i];
    //     //     var nextResults = new HashSet<long>();
    //     //     foreach (var target in results)
    //     //     {
    //     //         var source = instruction switch
    //     //         {
    //     //             Add add => target - add.X,
    //     //             Sub sub => sub.X - target,
    //     //             _ => throw new ArgumentOutOfRangeException()
    //     //         };
    //     //         if (instruction.If.IsTrue(source))
    //     //             nextResults.Add(source);
    //     //         if (!instruction.If.IsTrue(target))
    //     //             nextResults.Add(target);
    //     //     }
    //     //
    //     //     results = nextResults;
    //     // }
    //     //
    //     // return results.Count;
    // }
}
