using FFmpeg.AutoGen.CppSharpUnsafeGenerator.Definitions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator.Generation;

internal sealed class DelegatesGenerator : GeneratorBase<DelegateDefinition>
{
    public DelegatesGenerator(string path, GenerationContext context) : base(path, context)
    {
    }

    public static void Generate(string path, GenerationContext context)
    {
        using DelegatesGenerator g = new(path, context);
        g.Generate();
    }

    public override IEnumerable<string> Usings()
    {
        yield return "System";
        yield return "System.Runtime.InteropServices";
    }

    protected override void WriteConditionalUsings()
    {
        WriteLineWithoutIntent("#if NET6_0_OR_GREATER");
        WriteLineWithoutIntent("using CLong = System.Runtime.InteropServices.CLong;");
        WriteLineWithoutIntent("using CULong = System.Runtime.InteropServices.CULong;");
        WriteLineWithoutIntent("#endif");
        WriteLine();
    }

    protected override void GenerateDefinition(DelegateDefinition @delegate)
    {
        Array.ForEach(@delegate.Parameters, x => this.WriteParam(x, x.Name));

        string parameters = ParametersHelper.GetParameters(@delegate.Parameters, Context.IsLegacyGenerationOn);
        WriteLine("[UnmanagedFunctionPointer(CallingConvention.Cdecl)]");
        WriteLine($"public unsafe delegate {@delegate.ReturnType.Name} {@delegate.FunctionName} ({parameters});");

        // byte* twin of a callback with const char* parameters, which skips the string marshalling.
        string pointerFunctionName = $"{@delegate.FunctionName}_str";
        if (@delegate.PointerParameters != null)
        {
            string pointerParameters = ParametersHelper.GetParameters(@delegate.PointerParameters, Context.IsLegacyGenerationOn);
            WriteLine("[UnmanagedFunctionPointer(CallingConvention.Cdecl)]");
            WriteLine($"public unsafe delegate {@delegate.ReturnType.Name} {pointerFunctionName} ({pointerParameters});");
        }

        WriteLine($"public unsafe struct {@delegate.Name}");

        using (BeginBlock())
        {
            WriteLine("public IntPtr Pointer;");
            Write($"public static implicit operator {@delegate.Name}({@delegate.FunctionName} func) => ");
            Write($"new {@delegate.Name} {{ Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) }};");
            WriteLine();
            if (@delegate.PointerParameters != null)
            {
                Write($"public static implicit operator {@delegate.Name}({pointerFunctionName} func) => ");
                Write($"new {@delegate.Name} {{ Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) }};");
                WriteLine();
            }
        }

        WriteLine();
    }
}
