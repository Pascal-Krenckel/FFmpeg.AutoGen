using FFmpeg.AutoGen.CppSharpUnsafeGenerator.Definitions;
using System.Collections.Generic;
using System.Linq;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator.Generation;

internal sealed class MacrosGenerator : GeneratorBase<MacroDefinition>
{
    public MacrosGenerator(string path, GenerationContext context) : base(path, context) => IsTypeGenerationOn = true;

    public static void Generate(string path, GenerationContext context)
    {
        using MacrosGenerator g = new(path, context);
        g.Generate();
    }

    /// <summary>
    /// Sorted by name, except that a macro always comes after the macros it refers to: static readonly fields are
    /// initialized in declaration order, so a field declared before one it uses would read its default value.
    /// </summary>
    protected override IEnumerable<MacroDefinition> Query(IEnumerable<MacroDefinition> definitions)
    {
        MacroDefinition[] sorted = [.. definitions.OrderBy(d => d.Name)];
        Dictionary<string, MacroDefinition> byName = sorted.GroupBy(d => d.Name).ToDictionary(g => g.Key, g => g.First());
        var visited = new HashSet<string>();
        var result = new List<MacroDefinition>(sorted.Length);

        void Visit(MacroDefinition macro)
        {
            if (!visited.Add(macro.Name))
                return;
            foreach (string dependency in macro.Dependencies.OrderBy(d => d))
                if (byName.TryGetValue(dependency, out MacroDefinition definition))
                    Visit(definition);
            result.Add(macro);
        }

        foreach (MacroDefinition macro in sorted)
            Visit(macro);
        return result;
    }

    protected override void GenerateDefinition(MacroDefinition macro)
    {
        if (macro.Overloads.Count > 0)
        {
            foreach (MacroFunctionOverload overload in macro.Overloads)
            {
                this.WriteSummary(macro);
                string parameters = string.Join(", ", overload.Parameters.Select(p => $"{p.Type} @{p.Name}"));
                WriteLine($"public static {overload.ReturnType} {macro.Name}({parameters}) => unchecked({overload.Body});");
            }
        }
        else if (macro.IsValid)
        {
            // Not const: a const is copied into every assembly that uses it, so a new FFmpeg version
            // with a changed value would need all consumers to be recompiled.
            this.WriteSummary(macro);
            WriteLine($"public static readonly {macro.TypeName} {macro.Name} = {macro.Expression};");
        }
        else
            WriteLine($"// public static {macro.Name} = {macro.Expression};");
    }
}
