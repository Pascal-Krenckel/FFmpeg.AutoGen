using FFmpeg.AutoGen.CppSharpUnsafeGenerator.Definitions;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator.Generation;

internal sealed partial class FunctionsGenerator : GeneratorBase<ExportFunctionDefinition>
{
    private const string SuppressUnmanagedCodeSecurityAttribute = "[SuppressUnmanagedCodeSecurity]";
    private const string UnmanagedFunctionPointerAttribute = "[UnmanagedFunctionPointer(CallingConvention.Cdecl)]";
    public FunctionsGenerator(string path, GenerationContext context) : base(path, context) => IsTypeGenerationOn = true;

    public bool IsFacadeGenerationOn { get; set; }
    public bool IsVectorsGenerationOn { get; set; }
    public bool IsStaticallyLinkedGenerationOn { get; set; }
    public bool IsDynamicallyLinkedGenerationOn { get; set; }
    public bool IsDynamicallyLoadedGenerationOn { get; set; }

    public static void GenerateFacade(string path, GenerationContext context)
    {
        using FunctionsGenerator g = new(path, context);
        g.IsFacadeGenerationOn = true;
        g.Generate();
    }

    public static void GenerateVectors(string path, GenerationContext context)
    {
        using FunctionsGenerator g = new(path, context);
        g.IsVectorsGenerationOn = true;
        g.Generate();
    }


    public static void GenerateStaticallyLinked(string path, GenerationContext context)
    {
        using FunctionsGenerator g = new(path, context);
        g.IsStaticallyLinkedGenerationOn = true;
        g.Generate();
    }

    public static void GenerateDynamicallyLinked(string path, GenerationContext context)
    {
        using FunctionsGenerator g = new(path, context);
        g.IsDynamicallyLinkedGenerationOn = true;
        g.Generate();
    }

    public static void GenerateDynamicallyLoaded(string path, GenerationContext context)
    {
        using FunctionsGenerator g = new(path, context);
        g.IsDynamicallyLoadedGenerationOn = true;
        g.Generate();
    }

    public override IEnumerable<string> Usings()
    {
        yield return "System";
        yield return "System.Runtime.InteropServices";
        if (!Context.IsLegacyGenerationOn && (IsStaticallyLinkedGenerationOn || IsDynamicallyLinkedGenerationOn || IsDynamicallyLoadedGenerationOn))
            yield return "FFmpeg.AutoGen.Abstractions";
    }

    protected override void GenerateDefinitions(ExportFunctionDefinition[] functions)
    {
        if (IsDynamicallyLoadedGenerationOn)
        {
            WriteLine("public static bool ThrowErrorIfFunctionNotFound;");
            WriteLine("public static IFunctionResolver FunctionResolver;");
            WriteLine();
        }

        base.GenerateDefinitions(functions);

        if (IsStaticallyLinkedGenerationOn || IsDynamicallyLinkedGenerationOn || IsDynamicallyLoadedGenerationOn)
        {
            WriteLine("public unsafe static void Initialize()");

            using (BeginBlock())
                if (IsDynamicallyLoadedGenerationOn)
                {
                    WriteLine("if (FunctionResolver == null) FunctionResolver = FunctionResolverFactory.Create();");
                    WriteLine();
                    Array.ForEach(functions,GenerateDynamicallyLoaded);
                }
                else
                    Array.ForEach(functions, f => WriteLine($"vectors.{f.Name} = {f.Name};"));
        }
    }

    protected override void GenerateDefinition(ExportFunctionDefinition function)
    {
        if (IsFacadeGenerationOn)
            GenerateFacadeFunction(function);
        if (IsVectorsGenerationOn)
            GenerateVector(function);
        if (IsStaticallyLinkedGenerationOn)
            GenerateDllImport(function, "__Internal");
        if (IsDynamicallyLinkedGenerationOn)
            GenerateDllImport(function, $"{function.LibraryName}-{function.LibraryVersion}");
    }

    public void GenerateFacadeFunction(ExportFunctionDefinition function)
    {
        string parameterNames = ParametersHelper.GetParameterNames(function.Parameters);
        string parameters = ParametersHelper.GetParameters(function.Parameters, Context.IsLegacyGenerationOn, false);


        this.WriteSummary(function);
        Array.ForEach(function.Parameters, p => this.WriteParam(p, p.Name));
        this.WriteReturnComment(function);
        this.WriteObsoletion(function);
        // Functions with const char* parameters get a string and a byte* overload. Without a priority a
        // null argument matches both and the call does not compile (CS0121), so prefer the string one.
        if (function.Parameters.Any(p => p.Type.Name == "string"))
            WriteLine("[System.Runtime.CompilerServices.OverloadResolutionPriority(1)]");
        WriteLine($"public static {function.ReturnType.Name} {function.Name}({parameters}) => vectors.{function.DelegateName}({parameterNames});");
        WriteLine();

        if (parameters.Contains("[]"))
        {
            parameters = parameters.Replace("[]", "*");
            this.WriteSummary(function);
            Array.ForEach(function.Parameters, p => this.WriteParam(p, p.Name));
            this.WriteReturnComment(function);
            this.WriteObsoletion(function);
            WriteLine($"public static {function.ReturnType.Name} {function.Name}({parameters}) => vectors.{function.DelegateName}_ptr({parameterNames});");
            WriteLine();
        }

    }

    public void GenerateVector(ExportFunctionDefinition function)
    {
        GenerateDelegateType(function);
        string functionDelegateName = GetFunctionDelegateName(function);
        WriteLine($"public static {functionDelegateName} {function.DelegateName};"); // todo => throw new NotSupportedException();");
        WriteLine();

        string parameters = ParametersHelper.GetParameters(function.Parameters, Context.IsLegacyGenerationOn);
        if (parameters.Contains("[]"))
        {
            WriteLine($"public static {functionDelegateName}_ptr {function.DelegateName}_ptr;"); // todo => throw new NotSupportedException();");
            WriteLine();
        }
    }

    private void GenerateDllImport(ExportFunctionDefinition function, string libraryName)
    {
        this.WriteSummary(function);
        Array.ForEach(function.Parameters, x => this.WriteParam(x, x.Name));
        this.WriteReturnComment(function);

        this.WriteObsoletion(function);
        if (Context.SuppressUnmanagedCodeSecurity)
            WriteLine(SuppressUnmanagedCodeSecurityAttribute);

        WriteLine($"[DllImport(\"{libraryName}\", CallingConvention = CallingConvention.Cdecl)]");
        Array.ForEach(function.ReturnType.Attributes, WriteLine);

        string parameters = ParametersHelper.GetParameters(function.Parameters, Context.IsLegacyGenerationOn);
        WriteLine($"public static extern {function.ReturnType.Name} {function.Name}({parameters});");
        WriteLine();
    }

    private void GenerateDynamicallyLoaded(ExportFunctionDefinition function)
    {
        string delegateParameters = ParametersHelper.GetParameters(function.Parameters, Context.IsLegacyGenerationOn, false);

        string functionFieldName = $"vectors.{function.DelegateName}";
        WriteLine($"{functionFieldName} = ({delegateParameters}) =>");

        using (BeginBlock(true))
        {
            string functionDelegateName = GetFunctionDelegateName(function);
            string getDelegate = $"FunctionResolver.GetFunctionDelegate<vectors.{functionDelegateName}>(\"{function.LibraryName}\", \"{function.Name}\", ThrowErrorIfFunctionNotFound)";
            WriteLine($"{functionFieldName} = {getDelegate} ?? delegate {{ throw new NotSupportedException(); }};");
            string returnCommand = function.ReturnType.Name == "void" ? string.Empty : "return ";
            string parameterNames = ParametersHelper.GetParameterNames(function.Parameters);
            WriteLine($"{returnCommand}{functionFieldName}({parameterNames});");
        }

        WriteLine(";");
        WriteLine();

        if (delegateParameters.Contains("[]"))
        {
            delegateParameters = delegateParameters.Replace("[]", "*");

            functionFieldName = $"vectors.{function.Name}_ptr";
            WriteLine($"{functionFieldName} = ({delegateParameters}) =>");

            using (BeginBlock(true))
            {
                string functionDelegateName = GetFunctionDelegateName(function) + "_ptr";
                string getDelegate = $"FunctionResolver.GetFunctionDelegate<vectors.{functionDelegateName}>(\"{function.LibraryName}\", \"{function.Name}\", ThrowErrorIfFunctionNotFound)";
                WriteLine($"{functionFieldName} = {getDelegate} ?? delegate {{ throw new NotSupportedException(); }};");
                string returnCommand = function.ReturnType.Name == "void" ? string.Empty : "return ";
                string parameterNames = ParametersHelper.GetParameterNames(function.Parameters);
                WriteLine($"{returnCommand}{functionFieldName}({parameterNames});");
            }

            WriteLine(";");
            WriteLine();

        }
    }


    private void GenerateDelegateType(ExportFunctionDefinition function)
    {
        string functionDelegateName = GetFunctionDelegateName(function);
        if (Context.SuppressUnmanagedCodeSecurity)
            WriteLine(SuppressUnmanagedCodeSecurityAttribute);
        WriteLine(UnmanagedFunctionPointerAttribute);
        Array.ForEach(function.ReturnType.Attributes, WriteLine);
        string parameters = ParametersHelper.GetParameters(function.Parameters, Context.IsLegacyGenerationOn);
        WriteLine($"public delegate {function.ReturnType.Name} {functionDelegateName}({parameters});");
        if (parameters.Contains("[]"))
        {
            parameters = parameters.Replace("[]", "*");
            if (Context.SuppressUnmanagedCodeSecurity)
                WriteLine(SuppressUnmanagedCodeSecurityAttribute);
            WriteLine(UnmanagedFunctionPointerAttribute);
            Array.ForEach(function.ReturnType.Attributes, WriteLine);
            WriteLine($"public delegate {function.ReturnType.Name} {functionDelegateName + "_ptr"}({parameters});");

        }
    }

    private static string GetFunctionDelegateName(ExportFunctionDefinition function) => $"{function.DelegateName}_delegate";

}
