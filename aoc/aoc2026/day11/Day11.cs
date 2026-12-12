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
public class Day11(Day11.Instruction[] program)
{
    private static readonly R all = R.FromStartEnd(-(1L << 60), 1L << 60);

    public record Op(int Mul, long Add)
    {
        public static readonly Op Noop = new(1, 0);

        public long Apply(long x) => Mul * x + Add;
        public R Apply(R r) => Mul > 0 ? r.Shift(Add) : R.FromStartEnd(Add - r.End + 1, Add - r.Start + 1);
        public Op Then(Op next) => new(Mul * next.Mul, next.Mul * Add + next.Add);
        public Op Inverse() => this with { Add = -Mul * Add };
    }

    public abstract record Instruction(Op Op, Condition If)
    {
        public long Eval(long acc) => If.Range.Contains(acc) ? Op.Apply(acc) : acc;

        public IEnumerable<long> Sources(long target)
        {
            var source = Op.Inverse().Apply(target);
            if (If.Range.Contains(source))
                yield return source;
            if (!If.Range.Contains(target))
                yield return target;
        }
    }

    [Template(@"^acc = acc \+ (?<X>-?\d+)(?<If>.*)$", IsRegex = true)]
    public record Add(long X, Condition If) : Instruction(new Op(1, X), If);

    [Template(@"^acc = (?<X>-?\d+) - acc(?<If>.*)$", IsRegex = true)]
    public record Sub(long X, Condition If) : Instruction(new Op(-1, X), If);

    public abstract record Condition(R Range);

    [Template("")]
    public record Always() : Condition(all);

    [Template(" if acc < {Y}")]
    public record Less(long Y) : Condition(R.FromStartEnd(all.Start, Y));

    [Template(" if acc > {Y}")]
    public record Greater(long Y) : Condition(R.FromStartEnd(Y + 1, all.End));

    public void Solve()
    {
        Part1().Out("Part 1: ");
        Part2().Out("Part 2: ");
    }

    private long Part1() => program.Aggregate(2026L, (acc, instruction) => instruction.Eval(acc));

    private long Part2()
    {
        var split = program.Length < 50 ? 5 : 97;
        var values = Backward(split);
        var images = Forward(split).SelectMany(b => b.Value.Select(b.Key.Apply));

        var result = 0L;
        var i = 0;
        foreach (var (range, count) in images.Coverage())
        {
            while (i < values.Length && values[i] < range.Start)
                i++;
            for (; i < values.Length && values[i] < range.End; i++)
                result += count;
        }

        return result;
    }

    private Dictionary<Op, RangeSet> Forward(int count)
    {
        var branches = new Dictionary<Op, RangeSet> { [Op.Noop] = new([all]) };
        foreach (var instruction in program[..count])
        {
            var next = new Dictionary<Op, RangeSet>();
            foreach (var (op, ranges) in branches)
            {
                var cond = op.Inverse().Apply(instruction.If.Range);
                Merge(next, op.Then(instruction.Op), ranges.Intersect(cond));
                Merge(next, op, ranges.Except(cond));
            }

            branches = next;
        }

        return branches;

        static void Merge(Dictionary<Op, RangeSet> target, Op op, RangeSet ranges)
        {
            if (!ranges.IsEmpty)
                target[op] = target.TryGetValue(op, out var existing) ? existing.Union(ranges) : ranges;
        }
    }

    private long[] Backward(int from)
    {
        var values = new HashSet<long> { 2026 };
        foreach (var instruction in program[from..].Reverse())
            values = values.SelectMany(instruction.Sources).ToHashSet();
        return [.. values.Order()];
    }
}
