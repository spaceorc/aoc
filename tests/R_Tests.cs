using aoc;
using FluentAssertions;

public class R_Tests
{
    private static R Rng(long start, long end) => R.FromStartEnd(start, end);

    [Test]
    public void ExceptWith()
    {
        Rng(0, 10).ExceptWith([Rng(2, 4), Rng(6, 8)]).Should().Equal(Rng(0, 2), Rng(4, 6), Rng(8, 10));
        Rng(0, 10).ExceptWith([Rng(20, 10)]).Should().Equal(Rng(0, 10));
        Rng(0, 10).ExceptWith([Rng(5, 15)]).Should().Equal(Rng(0, 5));
        Rng(0, 10).ExceptWith([Rng(12, 15)]).Should().Equal(Rng(0, 10));
        Rng(0, 10).ExceptWith([Rng(1, 8), Rng(2, 3)]).Should().Equal(Rng(0, 1), Rng(8, 10));
    }

    [Test]
    public void ExceptWith_Random_AgainstBruteForce()
    {
        var random = new Random(42);
        var domain = Enumerable.Range(-40, 80).Select(x => (long)x).ToArray();
        for (var iteration = 0; iteration < 3000; iteration++)
        {
            var range = RandomRange(random);
            var others = Enumerable.Range(0, random.Next(0, 5)).Select(_ => RandomRange(random)).ToArray();

            var result = range.ExceptWith(others).ToArray();

            domain.Where(x => result.Any(r => r.Contains(x))).Should()
                .Equal(domain.Where(x => range.Contains(x) && !others.Any(o => o.Contains(x))));
            result.All(r => !r.IsEmpty).Should().BeTrue();
            result.Zip(result.Skip(1)).All(p => p.First.End < p.Second.Start).Should().BeTrue();
        }
    }

    private static R RandomRange(Random random)
    {
        var start = random.Next(-30, 30);
        return Rng(start, start + random.Next(-5, 10));
    }
}
