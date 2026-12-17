using CppSharp;
using CppSharp.AST;
using CppSharp.Parser;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ClangParser = CppSharp.ClangParser;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator;

internal sealed class Parser
{
    private bool _hasParsingErrors;

    public string[] Defines { get; init; } = [];
    public string[] IncludeDirs { get; init; } = [];
    public string[] SystemIncludeDirs { get; init; } = [];

    /// <summary>Windows SDK compatible headers (MinGW-w64), used when not running on Windows.</summary>
    public string? WindowsIncludeDir { get; init; }
    
    public ASTContext? Parse(bool throwOnError, params string[] sourceFiles)
    {
        try
        {
            return Parse(sourceFiles);
        }
        catch
        {
            if (throwOnError)
                throw;
            return null;
        }
    }

    public ASTContext Parse(params string[] sourceFiles)
    {
        _hasParsingErrors = false;
        ASTContext context = ParseInternal(sourceFiles);
      
        foreach (TranslationUnit unit in context.TranslationUnits)
        {
            foreach (Class @class in unit.Classes)
                if (!string.IsNullOrEmpty(@class.Name))
                    @class.Name = "_" + @class.Name;
            foreach (Enumeration @enum in unit.Enums)
                if (!string.IsNullOrEmpty(@enum.Name))
                    @enum.Name = "_" + @enum.Name;
            foreach (TypedefNameDecl typedef in unit.Typedefs)
                if (!string.IsNullOrEmpty(typedef.Name))
                    typedef.Name = "_" + typedef.Name;
            foreach (Event events in unit.Events)
                if (!string.IsNullOrEmpty(events.Name))
                    events.Name = "_" + events.Name;
        }

        return _hasParsingErrors ? throw new InvalidOperationException() : context;
    }

    private ASTContext ParseInternal(string[] sourceFiles)
    {
        ParserOptions parserOptions = new()
        {
            Verbose = true,
            ASTContext = new CppSharp.Parser.AST.ASTContext(),
            LanguageVersion = LanguageVersion.C99_GNU
        };

        if (OperatingSystem.IsWindows())
        {
            parserOptions.SetupMSVC(VisualStudioVersion.VS2019);
        }
        else
        {
            // The bindings describe the Windows x64 ABI (for example a 32-bit C long), and some headers
            // (hwcontext_dxva2.h, hwcontext_d3d11va.h, ...) need the Windows SDK. Off Windows, parse for a
            // Windows target against the MinGW-w64 headers instead of the host's own C library.
            if (string.IsNullOrWhiteSpace(WindowsIncludeDir) || !Directory.Exists(WindowsIncludeDir))
                throw new InvalidOperationException(
                    "Generating off Windows needs the MinGW-w64 headers (e.g. 'apt install mingw-w64-x86-64-dev'). " +
                    "Pass their include folder with --windows-headers if it is not found automatically.");

            parserOptions.TargetTriple = "x86_64-w64-windows-gnu";
            parserOptions.AddArguments("-fgnuc-version=4.2.1"); // MinGW headers need __GNUC__
            parserOptions.NoBuiltinIncludes = true;
            parserOptions.NoStandardIncludes = true;
            parserOptions.AddSystemIncludeDirs(parserOptions.BuiltinsDir);
            parserOptions.AddSystemIncludeDirs(WindowsIncludeDir);
            parserOptions.AddDefines("_UCRT"); // FFmpeg-Builds link the Universal CRT, whose FILE differs from msvcrt's
        }

        // Optional directories (--cuda, --opencl, --vulkan) are null when not given; passing null
        // to the native parser crashes it ("basic_string::_M_construct null not valid").
        foreach (var includeDir in IncludeDirs.Where(d => !string.IsNullOrWhiteSpace(d)))
            parserOptions.AddIncludeDirs(includeDir);
        foreach (var systemInclude in SystemIncludeDirs.Where(d => !string.IsNullOrWhiteSpace(d)))
            parserOptions.AddSystemIncludeDirs(systemInclude);

        foreach (var define in Defines)
            parserOptions.AddDefines(define);
        ParserResult result = ClangParser.ParseSourceFiles(sourceFiles, parserOptions);
        OnSourceFileParsed(sourceFiles, result);
        return ClangParser.ConvertASTContext(parserOptions.ASTContext);
    }

    private void OnSourceFileParsed(IEnumerable<string> files, ParserResult result)
    {
        switch (result.Kind)
        {
            case ParserResultKind.Success:
                Diagnostics.Message("Parsed '{0}'", string.Join(", ", files));
                break;
            case ParserResultKind.Error:
                Diagnostics.Error("Error parsing '{0}'", string.Join(", ", files));
                _hasParsingErrors = true;
                break;
            case ParserResultKind.FileNotFound:
                Diagnostics.Error("A file from '{0}' was not found", string.Join(",", files));
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }

        for (uint i = 0; i < result.DiagnosticsCount; ++i)
        {
            ParserDiagnostic diagnostics = result.GetDiagnostics(i);

            var message =
                $"{diagnostics.FileName}({diagnostics.LineNumber},{diagnostics.ColumnNumber}): {diagnostics.Level.ToString().ToLower()}: {diagnostics.Message}";
            Diagnostics.Message(message);
        }
    }
}
