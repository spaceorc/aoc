using System;
using System.Collections.Generic;
using System.Linq;
using aoc.Lib;
using aoc.ParseLib.Attributes;
using Spaceorc.Z3Wrap.Core;
using Spaceorc.Z3Wrap.Expressions.Numerics;

namespace aoc.aoc2026.day7;

// Day 7: Lava Flows (Потоки лавы)
//
// --- Сказка, часть 1 ---
//
// Эльфы останавливают поезд у подножия большого вулкана. Здесь, под
// пеплом и вулканической породой, из соображений безопасности закопана
// целая бочка *квантовой неопределённости*.
//
// Из дополнительных соображений безопасности (и уж точно не потому, что
// эльф, ответственный за лопату, забыл взять лопату) эльфы лопату
// не взяли.
//
// К счастью, неподалёку есть аварийная запасная лопата, которую можно
// найти, следуя очень удобным *инструкциям по поиску* аварийной
// запасной лопаты (твой вход); один из эльфов всегда держит их
// приклеенными изнутри к своей шляпе.
//
// Инструкции описывают набор двумерных *мест*, каждое из которых
// названо уникальной последовательностью заглавных букв. Места
// описываются такими способами:
//
//   - «X is at 123,456» означает, что место X находится в координатах
//     123,456.
//   - «Y is -2,+8 from X» означает, что координаты места Y можно найти,
//     начав в месте X и пройдя оттуда -2,+8. (Так, если X находится
//     в 123,456, то Y будет в 121,464.)
//   - «Z is between X and Y» означает, что место Z находится *ровно
//     посередине* между местами X и Y. (Так, если X в 123,456, а Y
//     в 121,464, то Z будет в 122,460.)
//
// Например:
//
//   A is at 10606,13707
//   B is +17,-161 from A
//   C is -91,+60 from D
//   E is at 10379,13888
//   G is +0,-0 from H
//   SHOVEL is between F and C
//   F is at 9960,13817
//   D is between E and B
//
// Лопату (SHOVEL) можно найти, следуя инструкциям по мере
// необходимости:
//
//   - SHOVEL посередине между F и C. F находится в 9960,13817, а C
//     неизвестно.
//   - C находится в -91,+60 от D, но где D — неизвестно.
//   - D посередине между E (в 10379,13888) и B (неизвестно).
//   - B находится в +17,-161 от A (который в 10606,13707). Значит,
//     B должно быть в 10623,13546.
//   - Теперь, когда известны B и E, D должно быть ровно посередине между
//     ними, в 10501,13717.
//   - Значит, C должно быть в 10410,13777 (-91,+60 от D).
//   - Поскольку SHOVEL ровно посередине между F (9960,13817) и C,
//     SHOVEL должна быть в 10185,13797.
//
// Итак, в этом примере SHOVEL находится в *10185,13797*.
//
// Передавая тебе документ из-под шляпы, эльф предупреждает быть
// осторожнее: там полно лишних инструкций про всё что угодно, кроме
// лопаты. *Каковы координаты SHOVEL?*
//
// --- Сказка, часть 2 ---
//
// Эльфы радостно находят лопату под грудой отличных метаморфических
// пород! К сожалению, возникла ещё одна проблема.
//
// В качестве ещё одного уровня безопасности эльфы на самом деле не знают
// и того, где закопана бочка квантовой неопределённости.
//
// К счастью, эльф, который дал тебе инструкции, помнит одну важную
// деталь: её закопали под гигантским X.
//
// Снова проверь инструкции по поиску. *Каковы координаты X?*
//
// --- Кратко ---
//
// Вход: строки трёх видов:
//   «X is at x,y»          — X стоит в точке (x,y);
//   «Y is dx,dy from X»    — Y = X + (dx,dy), числа со знаком;
//   «Z is between X and Y» — Z — середина отрезка XY.
// Порядок строк произвольный; есть лишние строки, в том числе
// ссылающиеся на неописанные места.
//
// Part 1: координаты места SHOVEL в виде «x,y».
//
// Part 2: координаты места X в виде «x,y» (по тем же инструкциям).
//
// Пример (sample.txt):
//   Part 1: 10185,13797
//   Part 2: — (в примере нет места X, ответа для примера не дано)

public class Day7([Atom(" ,")] string[][] input)
{
    private abstract record Location(string Name);

    // X is at x,y
    private record At(string Name, V Pos) : Location(Name)
    {
        public override string ToString() => $"{Name} is at {Pos.X},{Pos.Y}";
    }

    // Y is dx,dy from X
    private record Offset(string Name, V Delta, string From) : Location(Name)
    {
        public override string ToString() => $"{Name} is {Signed(Delta.X)},{Signed(Delta.Y)} from {From}";

        private static string Signed(Rational r) => r.Sign < 0 ? r.ToString() : $"+{r}";
    }

    // Z is between X and Y
    private record Between(string Name, string A, string B) : Location(Name)
    {
        public override string ToString() => $"{Name} is between {A} and {B}";
    }

    private static Location Parse(string[] line) => line switch
    {
        [var name, "is", "at", var x, var y] => new At(name, new(long.Parse(x), long.Parse(y))),
        [var name, "is", "between", var a, "and", var b] => new Between(name, a, b),
        [var name, "is", var dx, var dy, "from", var from] => new Offset(name, new(long.Parse(dx), long.Parse(dy)), from),
        _ => throw new FormatException(string.Join(" ", line)),
    };

    private readonly Location[] locations = [.. input.Select(Parse)];

    public void Solve()
    {
        Solve("SHOVEL").ToString(",").Out("Part 1: ");
        Solve("X").ToString(",").Out("Part 2: ");
    }
    
    private V Solve(string target)
    {
        using var context = new Z3Context();
        using var scope = context.SetUp();
        using var solver = context.CreateSolver();

        var vars = new Dictionary<string, RealExpr>();

        foreach (var at in locations.OfType<At>())
        {
            solver.Assert(Var($"{at.Name}.X") == at.Pos.X);
            solver.Assert(Var($"{at.Name}.Y") == at.Pos.Y);
        }

        foreach (var offset in locations.OfType<Offset>())
        {
            solver.Assert(Var($"{offset.Name}.X") == Var($"{offset.From}.X") + offset.Delta.X);
            solver.Assert(Var($"{offset.Name}.Y") == Var($"{offset.From}.Y") + offset.Delta.Y);
        }

        foreach (var between in locations.OfType<Between>())
        {
            solver.Assert(Var($"{between.Name}.X") == (Var($"{between.A}.X") + Var($"{between.B}.X")) / 2);
            solver.Assert(Var($"{between.Name}.Y") == (Var($"{between.A}.Y") + Var($"{between.B}.Y")) / 2);
        }

        if (solver.Check() != Z3Status.Satisfiable)
            throw new Exception("no solution");

        var model = solver.GetModel();
        return new V(model.GetRealValue(Var($"{target}.X")).ToLong(), model.GetRealValue(Var($"{target}.Y")).ToLong());

        RealExpr Var(string name)
        {
            if (vars.TryGetValue(name, out var res))
                return res;
            vars.Add(name, res = context.RealConst(name));
            return res;
        }
    }
}
