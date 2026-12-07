using System;

namespace aoc.ParseLib.Structures;

public abstract record TypeStructure(Type Type)
{
    public abstract object CreateObject(string source);

    // Whether this structure can parse the source. Used to pick a subtype of an abstract type.
    public virtual bool Matches(string source) => true;
}
