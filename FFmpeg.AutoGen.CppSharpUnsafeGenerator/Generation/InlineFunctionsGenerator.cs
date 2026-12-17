using FFmpeg.AutoGen.CppSharpUnsafeGenerator.Definitions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator.Generation;

internal sealed class InlineFunctionsGenerator : GeneratorBase<InlineFunctionDefinition>
{
    public InlineFunctionsGenerator(string path, GenerationContext context) : base(path, context) => IsTypeGenerationOn = true;

    public static void Generate(string path, GenerationContext context)
    {
        using InlineFunctionsGenerator g = new(path, context);
        g.Generate();
    }

    public override IEnumerable<string> Usings()
    {
        yield return "System";
        yield return "System.Runtime.CompilerServices";
    }

    protected override IEnumerable<InlineFunctionDefinition> Query(IEnumerable<InlineFunctionDefinition> functions) => base.Query(functions).Select(RewriteFunctionBody);

    protected override void GenerateDefinition(InlineFunctionDefinition function)
    {
        Array.ForEach(function.ReturnType.Attributes, WriteLine);
        string parameters = ParametersHelper.GetParameters(function.Parameters, Context.IsLegacyGenerationOn, false);

        this.WriteSummary(function);
        Array.ForEach(function.Parameters, p => this.WriteParam(p, p.Name));
        this.WriteReturnComment(function);

        this.WriteObsoletion(function);
        WriteAggressiveInlining();
        WriteLine($"public static {function.ReturnType.Name} {function.Name}({parameters})");
        // function.Body is the hand-ported C# body when the C body is unchanged (see RewriteFunctionBody),
        // otherwise it is the new C body, which needs porting by hand.
        var lines = function.Body.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        lines.ForEach(WriteLineWithoutIntent);
        WriteLine($"// original body hash: {function.OriginalBodyHash}");
        WriteLine();
    }

    private void WriteAggressiveInlining() => WriteLine("[MethodImpl(MethodImplOptions.AggressiveInlining)]");

    private InlineFunctionDefinition RewriteFunctionBody(InlineFunctionDefinition function)
    {
        if (Context.ExistingInlineFunctionMap.TryGetValue(function.Name, out var existing) && function.OriginalBodyHash == existing.OriginalBodyHash)
            return function with { Body = existing.Body };

        Console.WriteLine(existing == null
            ? $"Inline function {function.Name} is new: port its C body to C# by hand."
            : $"Inline function {function.Name} changed in C: port its new body to C# by hand.");
        return function;
    }
}
