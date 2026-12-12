using aoc;
using FluentAssertions;

public class RHelpers_Tests
{
    private static R Rng(long start, long end) => R.FromStartEnd(start, end);

    [Test]
    public void ToRangeSet()
    {
        new[] { Rng(4, 6), Rng(0, 2), Rng(2, 3) }.ToRangeSet().Should().Equal(Rng(0, 3), Rng(4, 6));
    }

    [Test]
    public void Coverage()
    {
        new[] { Rng(0, 4), Rng(2, 6), Rng(2, 3), Rng(8, 9), Rng(5, 5) }.Coverage().Should().Equal(
            (Rng(0, 2), 1),
            (Rng(2, 3), 3),
            (Rng(3, 4), 2),
            (Rng(4, 6), 1),
            (Rng(8, 9), 1));
    }

    [Test]
    public void Coverage_MergesAdjacentWithSameCount()
    {
        new[] { Rng(0, 2), Rng(2, 4), Rng(1, 3), Rng(3, 5) }.Coverage().Should().Equal(
            (Rng(0, 1), 1),
            (Rng(1, 4), 2),
            (Rng(4, 5), 1));
    }

    [Test]
    public void Coverage_Weighted()
    {
        new[] { (Rng(0, 4), 3L), (Rng(2, 6), -3L), (Rng(5, 7), 10L), (Rng(8, 9), 0L) }.Coverage().Should().Equal(
            (Rng(0, 2), 3L),
            (Rng(4, 5), -3L),
            (Rng(5, 6), 7L),
            (Rng(6, 7), 10L));
    }

    [Test]
    public void Overlay()
    {
        var items = new[] { ("a", Rng(0, 4)), ("b", Rng(2, 6)), ("c", Rng(8, 9)) };

        items.Overlay(x => x.Item2)
            .Select(x => (x.range, string.Concat(x.items.Select(i => i.Item1).Order())))
            .Should().Equal(
                (Rng(0, 2), "a"),
                (Rng(2, 4), "ab"),
                (Rng(4, 6), "b"),
                (Rng(8, 9), "c"));
    }

    [Test]
    public void Random_AgainstBruteForce()
    {
        var random = new Random(42);
        var domain = Enumerable.Range(-30, 70).Select(x => (long)x).ToArray();
        for (var iteration = 0; iteration < 2000; iteration++)
        {
            var ranges = Enumerable.Range(0, random.Next(0, 6))
                .Select(i =>
                {
                    var start = random.Next(-22, 22);
                    return (id: i, range: Rng(start, start + random.Next(0, 10)));
                })
                .ToArray();

            var coverage = ranges.Select(x => x.range).Coverage().ToArray();
            var overlay = ranges.Overlay(x => x.range).ToArray();

            foreach (var x in domain)
            {
                var expected = ranges.Where(r => r.range.Contains(x)).Select(r => r.id).Order().ToArray();
                coverage.Where(c => c.range.Contains(x)).Select(c => c.count).Sum().Should().Be(expected.Length);
                overlay.Where(o => o.range.Contains(x)).SelectMany(o => o.items.Select(i => i.id)).Order().Should().Equal(expected);
            }

            coverage.Zip(coverage.Skip(1)).All(p => p.First.range.End <= p.Second.range.Start).Should().BeTrue();
            overlay.Zip(overlay.Skip(1)).All(p => p.First.range.End <= p.Second.range.Start).Should().BeTrue();
            coverage.All(c => c.count > 0 && !c.range.IsEmpty).Should().BeTrue();

            var weighted = ranges.Select(x => (x.range, weight: (long)random.Next(-3, 4))).ToArray();
            var weightedCoverage = weighted.Coverage().ToArray();
            foreach (var x in domain)
                weightedCoverage.Where(c => c.range.Contains(x)).Sum(c => c.weight)
                    .Should().Be(weighted.Where(w => w.range.Contains(x)).Sum(w => w.weight));
            weightedCoverage.Zip(weightedCoverage.Skip(1))
                .All(p => p.First.range.End < p.Second.range.Start || p.First.range.End == p.Second.range.Start && p.First.weight != p.Second.weight)
                .Should().BeTrue();
            weightedCoverage.All(c => c.weight != 0 && !c.range.IsEmpty).Should().BeTrue();
        }
    }
}
