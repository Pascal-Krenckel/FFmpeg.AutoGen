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

        // byte* twin for selected callbacks; on .NET 5+ the function pointer conversion below covers the rest.
        string pointerFunctionName = $"{@delegate.FunctionName}_str";
        bool hasPointerDelegate = @delegate.PointerParameters != null && Context.PointerDelegateNames.Contains(@delegate.FunctionName);
        if (hasPointerDelegate)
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
            // Only the string delegate converts implicitly. null converts to every delegate and pointer type, so a
            // second implicit conversion makes passing null for a callback ambiguous (CS0037). The byte* delegate
            // and the function pointer therefore need a cast: (av_log_set_callback_callback_func)callback.
            if (hasPointerDelegate)
            {
                Write($"public static explicit operator {@delegate.Name}({pointerFunctionName} func) => ");
                Write($"new {@delegate.Name} {{ Pointer = func == null ? IntPtr.Zero : Marshal.GetFunctionPointerForDelegate(func) }};");
                WriteLine();
            }
            // A C# function pointer to an [UnmanagedCallersOnly] method: no delegate to keep alive and
            // no marshalling, with const char* as byte*. Function pointers to native code need .NET 5+.
            FunctionParameter[] pointerParameters = @delegate.PointerParameters ?? @delegate.Parameters;
            if (pointerParameters.All(p => !p.ByReference && !p.IsConstant))
            {
                string signature = string.Join(", ", pointerParameters.Select(p => ParametersHelper.GetTypeName(p.Type, Context.IsLegacyGenerationOn)).Append(@delegate.ReturnType.Name));
                WriteLineWithoutIntent("#if NET5_0_OR_GREATER");
                WriteLine($"public static explicit operator {@delegate.Name}(delegate* unmanaged[Cdecl]<{signature}> func) => new {@delegate.Name} {{ Pointer = (IntPtr)func }};");
                WriteLineWithoutIntent("#endif");
            }
        }

        WriteLine();
    }
}
