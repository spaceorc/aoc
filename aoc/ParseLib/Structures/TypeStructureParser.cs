using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using aoc.ParseLib.Attributes;

namespace aoc.ParseLib.Structures;

public static class TypeStructureParser
{
    public const string DefaultSeparators = " ;,:|=()\n";

    public static TypeStructure Parse(Type type, ICustomAttributeProvider? customAttributeProvider)
    {
        var context = TypeStructureParserContext.CreateRoot();
        var result = Parse(type, customAttributeProvider, context);
        context.Validate();
        return result;
    }

    public static TypeStructure Parse(
        Type type,
        ICustomAttributeProvider? parameterInfo,
        TypeStructureParserContext context
    )
    {
        var attributes = GetStructureAttributes(type, parameterInfo);
        foreach (var attribute in attributes)
            context.DeclareAttribute(attribute);

        var structureAttribute = context.GetStructureAttribute();
        if (structureAttribute == null)
            return IsPolymorphic(type) ? ParsePolymorphic(type, context) : new AtomStructure(type);

        context.UseAttribute(structureAttribute);
        return structureAttribute.CreateStructure(type, context);
    }

    // An abstract class (e.g. abstract record) is parsed as one of its concrete subtypes.
    private static bool IsPolymorphic(Type type) => type.IsClass && type.IsAbstract && !type.IsArray;

    private static PolymorphicStructure ParsePolymorphic(Type type, TypeStructureParserContext context)
    {
        var subtypes = type
            .Assembly
            .GetTypes()
            .Where(t => t is { IsClass: true, IsAbstract: false } && t.IsSubclassOf(type))
            .ToArray();
        if (subtypes.Length == 0)
            throw new InvalidOperationException($"Abstract type {type.Name} has no concrete subtypes to parse into");

        return new PolymorphicStructure(
            type,
            subtypes.Select(t => Parse(t, null, context.Nested(t.Name))).ToArray()
        );
    }

    public static List<StructureAttribute> GetStructureAttributes(params ICustomAttributeProvider?[] customAttributeProviders)
    {
        return customAttributeProviders
            .Where(customAttributeProvider => customAttributeProvider != null)
            .SelectMany(customAttributeProvider => customAttributeProvider!.GetCustomAttributes(false))
            .OfType<StructureAttribute>()
            .ToList();
    }
}
