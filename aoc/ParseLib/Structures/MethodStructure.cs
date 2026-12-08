using System;
using System.Linq;
using System.Reflection;

namespace aoc.ParseLib.Structures;

public record MethodStructure(MethodBase Method, TypeStructure Parameters)
{
    public static MethodStructure CreateStructure(MethodBase methodInfo)
    {
        var parameterInfos = methodInfo.GetParameters();
        var parameterTypes = parameterInfos.Select(p => p.ParameterType).ToArray();
        var genericType = typeof(Tuple<>)
            .Assembly
            .GetTypes()
            .Single(t => t.Name == $"Tuple`{parameterTypes.Length}");
        var tupleType = genericType.MakeGenericType(parameterTypes);
        var context = TypeStructureParserContext.CreateRoot();
        for (var i = 0; i < parameterInfos.Length; i++)
        {
            foreach (var attribute in TypeStructureParser.GetStructureAttributes(parameterInfos[i]))
                context.DeclareParentAttribute($"{i + 1}", attribute);
        }

        // For a constructor the structure attributes are on the class, not on the constructor itself.
        ICustomAttributeProvider attributesProvider = methodInfo is ConstructorInfo ? methodInfo.DeclaringType! : methodInfo;
        var parametersStructure = TypeStructureParser.Parse(tupleType, attributesProvider, context);
        context.Validate();
        return new MethodStructure(methodInfo, parametersStructure);
    }

    public object?[] CreateParameters(string source)
    {
        var result = Parameters.CreateObject(source);
        var parameters = new object?[Method.GetParameters().Length];
        for (var i = 0; i < parameters.Length; i++)
            parameters[i] = result.GetType().GetProperty($"Item{i + 1}")!.GetValue(result);

        return parameters;
    }
}
