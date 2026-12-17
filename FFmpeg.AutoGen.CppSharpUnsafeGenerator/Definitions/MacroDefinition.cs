using System;
using System.Collections.Generic;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator.Definitions;

internal record MacroDefinition : IDefinition, ICanGenerateXmlDoc
{
    /// <summary>The C# expression, or the C text while the macro isn't processed or can't be translated.</summary>
    public string Expression { get; set; }

    /// <summary>The replacement text as written in the header.</summary>
    public string SourceExpression { get; init; }

    /// <summary>
    /// Whether the #define is function-like, i.e. its name is directly followed by '('.
    /// Null when the definition couldn't be found in its header.
    /// </summary>
    public bool? IsFunctionLike { get; init; }

    /// <summary>The C# overloads generated for a function-like macro; empty when it can't be translated.</summary>
    public List<MacroFunctionOverload> Overloads { get; } = [];

    /// <summary>The names of the other macros the expression of this macro refers to.</summary>
    public HashSet<string> Dependencies { get; } = [];
    public string TypeName { get; set; }
    public bool IsValid { get; set; }
    public bool IsConst { get; set; }
    public string Content { get; set; }
    public string Name { get; init; }

    public virtual bool Equals(MacroDefinition definition) => definition is not null && Name == definition.Name;
    public bool Equals(IDefinition other) => other is MacroDefinition definition && Equals(definition);
    public override int GetHashCode() => HashCode.Combine(Name);
}

/// <summary>One C# method generated for a function-like macro.</summary>
internal sealed record MacroFunctionOverload(string ReturnType, IReadOnlyList<(string Type, string Name)> Parameters, string Body);
