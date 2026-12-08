using System;
using System.Collections.Generic;
using System.Linq;
using aoc.Lib;
using aoc.ParseLib.Attributes;

namespace aoc.aoc2026.day8;

// Day 8: Word Pass (Словесный перевал)
//
// --- Сказка, часть 1 ---
//
// Этот горный перевал — единственный вход в большой подземный
// коллектор *нейтрино*, поэтому эльфы позаботились о том, чтобы
// поставить здесь отдельную железнодорожную станцию для удобной
// перевозки нейтрино.
//
// Чтобы попасть внутрь, нужно знать особое слово — пароль перевала.
// Раньше пароль перевала было слишком легко угадать, так что теперь
// эльфы генерируют его антикриптографически из *зерна* и нескольких
// *параметров* (твой вход). После генерации ты проходишь проверку
// паролем перевала, передав пароль перевала смотрителю перевала.
//
// *Зерно* — короткая строка букв, служащая отправной точкой алгоритма
// удлинения строки. Алгоритм позволяет получить из зерна гораздо более
// длинную строку букв. *Параметры* говорят, какие буквы этой длинной
// строки и есть настоящий пароль.
//
// Алгоритм удлиняет зерно в гораздо более длинную строку за серию
// *шагов*. Каждый шаг берёт строку с предыдущего шага и выдаёт новую,
// более длинную строку. (На шаге 1 предыдущего шага нет, поэтому на
// вход идёт зерно.)
//
// На каждом шаге N (начиная с N=1) найди N букв, начинающихся с N-й
// буквы строки, и допиши эти буквы *в обратном порядке* в конец
// строки. Так, шаг 1 использует только первую букву строки, шаг 2 —
// 2 буквы, начиная со 2-й, шаг 3 — 3 буквы, начиная с 3-й, и так далее.
//
// Например, пусть дано:
//
//   Seed: abcde
//   Password start: 60
//   Password length: 8
//
// Сначала удлини зерно с помощью алгоритма, пока строка не станет
// достаточно длинной, чтобы содержать пароль. На диаграмме ^ указывает
// на буквы, которые сейчас будут скопированы, а v — куда эти буквы
// попали (*в обратном порядке*) после шага:
//
//   Шаг 1:
//   abcde
//   ^    v
//   abcdea
//
//   Шаг 2:
//   abcdea
//    ^^   vv
//   abcdeacb
//
//   Шаг 3:
//   abcdeacb
//     ^^^   vvv
//   abcdeacbedc
//
//   Шаг 4:
//   abcdeacbedc
//      ^^^^    vvvv
//   abcdeacbedccaed
//
//   Шаг 5:
//   abcdeacbedccaed
//       ^^^^^      vvvvv
//   abcdeacbedccaedebcae
//
//   Шаг 6:
//   abcdeacbedccaedebcae
//        ^^^^^^         vvvvvv
//   abcdeacbedccaedebcaecdebca
//
//   Шаг 7:
//   abcdeacbedccaedebcaecdebca
//         ^^^^^^^             vvvvvvv
//   abcdeacbedccaedebcaecdebcaaccdebc
//
//   Шаг 8:
//   abcdeacbedccaedebcaecdebcaaccdebc
//          ^^^^^^^^                  vvvvvvvv
//   abcdeacbedccaedebcaecdebcaaccdebcdeaccdeb
//
//   Шаг 9:
//   abcdeacbedccaedebcaecdebcaaccdebcdeaccdeb
//           ^^^^^^^^^                        vvvvvvvvv
//   abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccde
//
//   Шаг 10:
//   abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccde
//            ^^^^^^^^^^                               vvvvvvvvvv
//   abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccd
//
//   Шаг 11:
//   abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccd
//             ^^^^^^^^^^^                                       vvvvvvvvvvv
//   abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc
//
// Когда строка достаточно длинная, чтобы содержать пароль, его можно
// прочитать по параметрам «Password start» и «Password length»:
//
//   Пароль с 60-й буквы, длиной 8 букв:
//   abcdeacbedccaedebcaecdebcaaccdebcdeaccdebbedeaccdeacbedeaccdceacbedeacc
//                                                              ^^^^^^^^
//
// Итак, в этом примере пароль — *dceacbed*.
//
// С зерном, началом и длиной пароля, которые тебе дали эльфы: *каков
// пароль?*
//
// --- Сказка, часть 2 ---
//
// Смотритель перевала говорит, что пароль перевала проверку не
// проходит. Эльфы на мгновение выглядят обеспокоенными, но потом
// вспоминают, что забыли рассказать тебе о недавнем изменении
// протокола безопасности:
//
// К значению «Password start» нужно прибавить 100000000000000.
//
// Итак, на том же примере:
//
//   Seed: abcde
//   Password start: 60
//   Password length: 8
//
// Настоящее начало пароля в этом примере — 100000000000060. Если
// прогнать алгоритм удлинения строки ещё немного дольше, правильный
// пароль найдётся в удлинённой строке: 8 букв, начиная со
// 100000000000060-й, — edebcaac.
//
// Прибавь 100000000000000 к началу пароля. *Каков новый пароль?*
//
// --- Кратко ---
//
// Вход: зерно (строка букв), начало пароля и длина пароля.
//
// Строка растёт по шагам N = 1, 2, 3, ...: на шаге N берутся N букв,
// начиная с N-й (нумерация с 1), и дописываются в конец в обратном
// порядке.
//
// Part 1: пароль — Password length букв, начиная с буквы номер
//         Password start (с 1) в получившейся строке.
//
// Part 2: то же самое, но начало пароля = Password start + 100000000000000
//         (100 триллионов). Длина пароля прежняя.
//
// Пример (sample.txt):
//   Part 1: dceacbed
//   Part 2: edebcaac

[Template("Seed: {seed} Password start: {start} Password length: {length}")]
public class Day8(string seed, int start, int length)
{
    public void Solve()
    {
        Part1().Out("Part 1: ");
        Part2().Out("Part 2: ");
    }

    private string Part1()
    {
        var psw = seed.ToList();
        var n = 0;
        while (psw.Count < start + length)
        {
            for (int i = n + n; i >= n; i--)
                psw.Add(psw[i]);
            n++;
        }

        return new string(psw[(start - 1)..(start - 1 + length)].ToArray());
    }

    private string Part2()
    {
        var add = 100000000000000;
        var psw = Enumerable.Range(0, seed.Length).ToList();
        var n = 0;
        for (int ii = 0; ii < 100; ii++)
        {
            for (int i = n + n; i >= n; i--)
                psw.Add(psw[i]);
            n++;
        }

        var res = new List<char>();
        for (long i = start - 1 + add; i < start + length - 1 + add; i++)
        {
            res.Add(seed[(int)CalcAtT(i)]);
        }

        return new string(res.ToArray());


        // T
        // 0: S 
        // 1: S + 1
        // 2: S + 1 + 2
        // 3: S + 1 + 2 + 3
        // ...
        // K: S + 1 + ... + K = S + (1 + K) * K / 2 >= T (К добавленных кусков съели Т элементов) 
        //                                          == T + 1
        // (1 + K) * K = (T + 1 - S) * 2 = C
        // K^2 + K - C = 0
        // K = floor((-1 + sqrt(1 + 4 * C)) / 2)
        // D = S + (1 + K) * K / 2, D <= T

        long GetT(long K, long P) => GetK1(K) + P;

        (long K, long P) GetKP(long T)
        {
            // По позиции возвращает из какого добавленного куска по номеру
            // и из какой позиции в этом добавленном куске нужно взять этот самый T.

            var S = seed.Length;
            var C = (T + 1 - S) * 2;
            var K = (long)Math.Floor(-1 + Math.Sqrt(1 + 4 * C) / 2);
            var D = S + (1 + K) * K / 2;
            var D2 = S + (1 + (K + 1)) * (K + 1) / 2;
            if (!(D <= T && T < D2))
            {
                K++;
                D = S + (1 + K) * K / 2;
                D2 = S + (1 + (K + 1)) * (K + 1) / 2;
            }

            if (!(D <= T && T < D2))
                throw new Exception("WTF");

            return (K, T - D);
        }

        long GetKLen(long K) => K + 1;
        long GetK1(long K) => seed.Length + K * (K + 1) / 2;
        (long K1, long K2) GetK12(long K) => (GetK1(K), GetK1(K + 1) - 1);

        long CalcAtT(long T)
        {
            if (T < psw.Count)
                return psw[(int)T];
            var (K, P) = GetKP(T);
            return CalcAt(K, P);
        }

        long CalcAt(long K, long P)
        {
            var T = GetT(K, P);
            if (T < psw.Count)
                return psw[(int)T];

            // var (K, P) = GetKP(T);
            // var (K1, K2) = GetK12(K);
            var S = seed.Length;
            var K1 = K;
            var K2 = K1 + GetKLen(K) - 1;

            // Посчитаем раскладку этого куска.
            // 
            var (K1K, K1P) = GetKP(K1);
            var (K2K, K2P) = GetKP(K2);

            // P - Это позиция с конца этой раскладки.
            if (K2P - P >= 0)
            {
                var RK = K2K;
                var RP = K2P - P;
                return CalcAt(RK, RP);
            }

            K2K--;
            P -= (K2P + 1);

            // X кусков с конца
            // 1: K2Len
            // 2: K2Len + (K2Len - 1)
            // 3: K2Len + (K2Len - 1) + (K2Len - 2)
            // X: K2Len + (K2Len - 1) + (K2Len - 2) + ... + (K2Len - X + 1)
            // (K2Len + (K2Len - X + 1)) / 2 * X >= P (X добавленных кусков съели P элементов)
            //                                   == P + 1
            // (2 * K2Len + 1 - X) * X == (P + 1) * 2
            // A = -1, B = 2 * K2Len + 1, C = -(P + 1) * 2
            var K2Len = GetKLen(K2K);
            var A = -1;
            var B = 2 * K2Len + 1;
            var C = -P * 2;
            var X = (long)((-B + Math.Sqrt(B * B - 4 * A * C)) / 2 / A);
            var DX = (K2Len + (K2Len - X + 1)) * X / 2;
            var DX2 = (K2Len + (K2Len - (X + 1) + 1)) * (X + 1) / 2;
            if (!(DX <= P && P < DX2))
            {
                X++;
                DX = (K2Len + (K2Len - X + 1)) * X / 2;
                DX2 = (K2Len + (K2Len - (X + 1) + 1)) * (X + 1) / 2;
            }

            if (!(DX <= P && P < DX2))
                throw new Exception("WTF");

            P -= DX;

            var XRK = K2K - X;
            var XRP = GetKLen(XRK) - P - 1;

            return CalcAt(XRK, XRP);
        }
    }
}
