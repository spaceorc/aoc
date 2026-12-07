using System;
using System.Linq;

namespace aoc.ParseLib.Structures;

// An abstract type parsed as one of its concrete subtypes.
// Each subtype has its own structure (usually a class-level [Template]);
// the one whose structure matches the source is used.
public record PolymorphicStructure(Type Type, params TypeStructure[] Options) : TypeStructure(Type)
{
    public override bool Matches(string source) => Options.Any(o => o.Matches(source));

    public override object CreateObject(string source)
    {
        var matching = Options.Where(o => o.Matches(source)).ToArray();
        return matching.Length switch
        {
            1 => matching[0].CreateObject(source),
            0 => throw new InvalidOperationException($"No subtype of {Type.Name} matches. Source: {source}"),
            _ => throw new InvalidOperationException(
                $"Several subtypes of {Type.Name} match: {string.Join(", ", matching.Select(o => o.Type.Name))}. Source: {source}"
            ),
        };
    }
}
