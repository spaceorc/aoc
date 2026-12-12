using aoc;
using FluentAssertions;

public class RangeSet_Tests
{
    private static R Rng(long start, long end) => R.FromStartEnd(start, end);

    [Test]
    public void Constructor_NormalizesInput()
    {
        var set = new RangeSet([Rng(5, 7), Rng(0, 2), Rng(1, 3), Rng(3, 4), Rng(10, 10), Rng(6, 9)]);

        set.Should().Equal(Rng(0, 4), Rng(5, 9));
        set.Size.Should().Be(8);
    }

    [Test]
    public void Empty()
    {
        RangeSet.Empty.IsEmpty.Should().BeTrue();
        new RangeSet([Rng(3, 3)]).IsEmpty.Should().BeTrue();
        RangeSet.Empty.Intersect(Rng(0, 10)).IsEmpty.Should().BeTrue();
        RangeSet.Empty.Except(Rng(0, 10)).IsEmpty.Should().BeTrue();
        RangeSet.Empty.Contains(0).Should().BeFalse();
    }

    [Test]
    public void Contains()
    {
        var set = new RangeSet([Rng(0, 3), Rng(5, 6)]);

        Enumerable.Range(-2, 10).Where(x => set.Contains(x)).Should().Equal(0, 1, 2, 5);
    }

    [Test]
    public void Intersect_Range()
    {
        var set = new RangeSet([Rng(0, 3), Rng(5, 8), Rng(10, 12)]);

        set.Intersect(Rng(2, 11)).Should().Equal(Rng(2, 3), Rng(5, 8), Rng(10, 11));
        set.Intersect(Rng(3, 5)).IsEmpty.Should().BeTrue();
        set.Intersect(Rng(6, 7)).Should().Equal(Rng(6, 7));
    }

    [Test]
    public void Except_Range()
    {
        var set = new RangeSet([Rng(0, 3), Rng(5, 8), Rng(10, 12)]);

        set.Except(Rng(2, 11)).Should().Equal(Rng(0, 2), Rng(11, 12));
        set.Except(Rng(6, 7)).Should().Equal(Rng(0, 3), Rng(5, 6), Rng(7, 8), Rng(10, 12));
        set.Except(Rng(3, 5)).Should().Equal(set);
        set.Except(Rng(6, 6)).Should().Equal(set);
        set.Intersect(Rng(6, 6)).IsEmpty.Should().BeTrue();
    }

    [Test]
    public void Union()
    {
        var a = new RangeSet([Rng(0, 3), Rng(10, 12)]);
        var b = new RangeSet([Rng(3, 5), Rng(7, 8)]);

        a.Union(b).Should().Equal(Rng(0, 5), Rng(7, 8), Rng(10, 12));
        a.Union(Rng(2, 11)).Should().Equal(Rng(0, 12));
    }

    [Test]
    public void Random_AgainstBruteForce()
    {
        var random = new Random(42);
        for (var iteration = 0; iteration < 2000; iteration++)
        {
            var a = RandomSet(random);
            var b = RandomSet(random);
            var r = RandomRange(random);
            var pa = Points(a);
            var pb = Points(b);
            var pr = Points(r);

            Points(a.Intersect(r)).Should().Equal(pa.Intersect(pr));
            Points(a.Except(r)).Should().Equal(pa.Except(pr));
            Points(a.Union(r)).Should().Equal(pa.Union(pr).Order());
            Points(a.Intersect(b)).Should().Equal(pa.Intersect(pb));
            Points(a.Except(b)).Should().Equal(pa.Except(pb));
            Points(a.Union(b)).Should().Equal(pa.Union(pb).Order());
            Domain.Where(a.Contains).Should().Equal(pa);
            a.Size.Should().Be(pa.Length);

            foreach (var set in new[] { a.Intersect(r), a.Except(r), a.Intersect(b), a.Except(b), a.Union(b) })
                set.Zip(set.Skip(1)).All(p => p.First.End < p.Second.Start && !p.First.IsEmpty && !p.Second.IsEmpty).Should().BeTrue();
        }
    }

    private static readonly long[] Domain = Enumerable.Range(-30, 70).Select(x => (long)x).ToArray();

    private static long[] Points(IEnumerable<R> ranges) => Domain.Where(x => ranges.Any(r => r.Contains(x))).ToArray();
    private static long[] Points(R range) => Points([range]);

    private static R RandomRange(Random random)
    {
        var start = random.Next(-22, 22);
        return Rng(start, start + random.Next(0, 10));
    }

    private static RangeSet RandomSet(Random random) =>
        new(Enumerable.Range(0, random.Next(0, 5)).Select(_ => RandomRange(random)));
}
