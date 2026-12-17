using CppSharp.AST;
using FFmpeg.AutoGen.CppSharpUnsafeGenerator.Definitions;
using FFmpeg.AutoGen.CppSharpUnsafeGenerator.Generation;
using FFmpeg.AutoGen.CppSharpUnsafeGenerator.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator;

internal class Program
{
    internal static void Main(string[] args)
    {
        CliOptions options = CliOptions.ParseArgumentsStrict(args);

        if (options.Verbose)
        {
            Console.WriteLine($"Working path: {Environment.CurrentDirectory}");
            Console.WriteLine($"Solution path: {options.SolutionDir}");
            Console.WriteLine($"FFmpeg headers path: {options.FFmpegIncludesDir}");
            Console.WriteLine($"FFmpeg binaries path: {options.FFmpegBinDir}");
            Console.WriteLine($"Namespace name: {options.Namespace}");
            Console.WriteLine($"Type name: {options.TypeName}");
        }

        string cuda = options.Cuda;
        string openCL = options.OpenCL;
        string vulkan = options.Vulkan;



        List<ASTContext> astContexts = [.. Parse([options.FFmpegIncludesDir], [cuda, openCL, vulkan], options.WindowsHeaders).Where(c => c != null)];

        // process
        FunctionExport[] functionExports = [.. FunctionExportHelper.LoadFunctionExports(options.FFmpegBinDir)];
        ProcessingContext processingContext = new()
        {
            IgnoreUnitNames = ["__NSConstantString_tag"],
            TypeAliases = { { "int64_t", typeof(long) } },
            WellKnownMacros =
            {
                { "FFERRTAG", typeof(int) },
                { "MKTAG", typeof(int) },
                { "UINT64_C", typeof(ulong) },
                { "AV_VERSION_INT", typeof(int) },
                { "AV_VERSION", typeof(string) },
                { "_DHUGE_EXP", typeof(int) },
                { "_DMAX", typeof(long) },
                { "_FMAX", typeof(long) },
                { "_LMAX", typeof(long) }
            },
            HandWrittenMacros = ["AVERROR", "AV_VERSION_DOT"],
            FunctionExportMap = functionExports
                .GroupBy(x => x.Name)
                .Select(x => x.First()) // Eliminate duplicated names
                .ToDictionary(x => x.Name),
            NoCustomStringMarshal = options.NoCustomStringMarshal,
        };
        ASTProcessor processor = new(processingContext);
        astContexts.ForEach(processor.Process);

        // generate files
        IEnumerable<InlineFunctionDefinition> inlineFunctions = ExistingInlineFunctionsHelper.LoadInlineFunctions(Path.Combine(options.SolutionDir, "FFmpeg.AutoGen", "generated", $"{options.TypeName}.functions.inline.g.cs"));
        GenerationContext generationContext = new()
        {
            Namespace = options.Namespace,
            TypeName = options.TypeName,
            SuppressUnmanagedCodeSecurity = options.SuppressUnmanagedCodeSecurity,
            LibraryVersionMap = functionExports
                .Select(x => new { x.LibraryName, x.LibraryVersion })
                .Distinct()
                .ToDictionary(x => x.LibraryName, x => x.LibraryVersion),
            Definitions = [.. processingContext.Definitions],
            ExistingInlineFunctionMap = inlineFunctions.ToDictionary(f => f.Name),
            // Runs for every log line, and its fmt is only useful passed on with the va_list to av_log_format_line.
            PointerDelegateNames = ["av_log_set_callback_callback"],
            SolutionDir = options.SolutionDir,
            FileHeader = options.FileHeader,
        };

        GenerateLegacyFFmpegAutoGen(generationContext);
        GenerateAbstractions(generationContext);
        GenerateStaticallyLinkedBindings(generationContext);
        GenerateDynamicallyLinkedBindings(generationContext);
        GenerateDynamicallyLoadedBindings(generationContext);
    }


    private static IEnumerable<ASTContext> Parse(string[] includesDirs, string[] systemDirs, string windowsIncludeDir)
    {
        Parser p = new()
        {
            IncludeDirs = includesDirs,
            SystemIncludeDirs = systemDirs,
            WindowsIncludeDir = windowsIncludeDir,
            Defines = ["__STDC_CONSTANT_MACROS"],

        };

        // libavutil
        yield return p.Parse("libavutil/avutil.h");
        yield return p.Parse("libavutil/audio_fifo.h");
        yield return p.Parse("libavutil/channel_layout.h");
        yield return p.Parse("libavutil/cpu.h");
        yield return p.Parse("libavutil/display.h");
        yield return p.Parse("libavutil/file.h");
        yield return p.Parse("libavutil/frame.h");
        yield return p.Parse("libavutil/opt.h");
        yield return p.Parse("libavutil/imgutils.h");
        yield return p.Parse("libavutil/time.h");
        yield return p.Parse("libavutil/timecode.h");
        yield return p.Parse("libavutil/tree.h");
        yield return p.Parse("libavutil/stereo3d.h");

        yield return p.Parse("libavutil/hwcontext.h");
        yield return p.Parse("libavutil/hwcontext_dxva2.h");
        yield return p.Parse("libavutil/hwcontext_d3d11va.h");
        yield return p.Parse("libavutil/hwcontext_d3d12va.h");
        yield return p.Parse(false, "libavutil/hwcontext_cuda.h");
        yield return p.Parse(false, "libavutil/hwcontext_opencl.h");
        yield return p.Parse(false, "libavutil/hwcontext_vulkan.h");

        yield return p.Parse("libavutil/hdr_dynamic_metadata.h");
        yield return p.Parse("libavutil/mastering_display_metadata.h");

        // libswresample
        yield return p.Parse("libswresample/swresample.h");

        // libswscale
        yield return p.Parse("libswscale/swscale.h");

        // libavcodec
        yield return p.Parse("libavcodec/avcodec.h");
        yield return p.Parse("libavcodec/bsf.h");
        yield return p.Parse("libavcodec/dxva2.h");
        yield return p.Parse("libavcodec/d3d11va.h");

        // libavformat
        yield return p.Parse("libavformat/avformat.h");

        // libavfilter
        yield return p.Parse("libavfilter/avfilter.h");
        yield return p.Parse("libavfilter/buffersrc.h");
        yield return p.Parse("libavfilter/buffersink.h");

        // libavdevice
        yield return p.Parse("libavdevice/avdevice.h");
    }

    private static void GenerateLegacyFFmpegAutoGen(GenerationContext baseContext)
    {
        GenerationContext context = baseContext with
        {
            IsLegacyGenerationOn = true,
            OutputDir = Path.Combine(baseContext.SolutionDir, "FFmpeg.AutoGen", "generated")
        };

        LibrariesGenerator.Generate($"{context.TypeName}.libraries.g.cs", context);
        MacrosGenerator.Generate($"{context.TypeName}.macros.g.cs", context);
        EnumsGenerator.Generate("Enums.g.cs", context);
        DelegatesGenerator.Generate("Delegates.g.cs", context);
        FixedArraysGenerator.Generate("Arrays.g.cs", context);
        StructuresGenerator.Generate("Structs.g.cs", context);
        FunctionsGenerator.GenerateFacade($"{context.TypeName}.functions.facade.g.cs", context);
        InlineFunctionsGenerator.Generate($"{context.TypeName}.functions.inline.g.cs", context);
        FunctionsGenerator.GenerateVectors("vectors.g.cs", context with { TypeName = "vectors" });
        FunctionsGenerator.GenerateDynamicallyLoaded("DynamicallyLoadedBindings.g.cs", context with { TypeName = "DynamicallyLoadedBindings" });
    }

    private static void GenerateAbstractions(GenerationContext baseContext)
    {
        GenerationContext context = baseContext with
        {
            Namespace = $"{baseContext.Namespace}.Abstractions",
            OutputDir = Path.Combine(baseContext.SolutionDir, "FFmpeg.AutoGen.Abstractions", "generated")
        };

        MacrosGenerator.Generate($"{context.TypeName}.macros.g.cs", context);
        EnumsGenerator.Generate("Enums.g.cs", context);
        DelegatesGenerator.Generate("Delegates.g.cs", context);
        FixedArraysGenerator.Generate("Arrays.g.cs", context);
        StructuresGenerator.Generate("Structs.g.cs", context);
        FunctionsGenerator.GenerateFacade($"{context.TypeName}.functions.facade.g.cs", context);
        FunctionsGenerator.GenerateVectors("vectors.g.cs", context with { TypeName = "vectors" });
        InlineFunctionsGenerator.Generate($"{context.TypeName}.functions.inline.g.cs", context);
    }

    private static void GenerateStaticallyLinkedBindings(GenerationContext baseContext)
    {
        GenerationContext context = baseContext with
        {
            Namespace = $"{baseContext.Namespace}.Bindings.StaticallyLinked",
            TypeName = "StaticallyLinkedBindings",
            OutputDir = Path.Combine(baseContext.SolutionDir, "FFmpeg.AutoGen.Bindings.StaticallyLinked", "generated")
        };
        FunctionsGenerator.GenerateStaticallyLinked("StaticallyLinkedBindings.g.cs", context);
    }

    private static void GenerateDynamicallyLinkedBindings(GenerationContext baseContext)
    {
        GenerationContext context = baseContext with
        {
            Namespace = $"{baseContext.Namespace}.Bindings.DynamicallyLinked",
            TypeName = "DynamicallyLinkedBindings",
            OutputDir = Path.Combine(baseContext.SolutionDir, "FFmpeg.AutoGen.Bindings.DynamicallyLinked", "generated")
        };

        FunctionsGenerator.GenerateDynamicallyLinked("DynamicallyLinkedBindings.g.cs", context);
    }

    private static void GenerateDynamicallyLoadedBindings(GenerationContext baseContext)
    {
        GenerationContext context = baseContext with
        {
            Namespace = $"{baseContext.Namespace}.Bindings.DynamicallyLoaded",
            TypeName = "DynamicallyLoadedBindings",
            OutputDir = Path.Combine(baseContext.SolutionDir, "FFmpeg.AutoGen.Bindings.DynamicallyLoaded", "generated")
        };

        LibrariesGenerator.Generate("DynamicallyLoadedBindings.libraries.g.cs", context);
        FunctionsGenerator.GenerateDynamicallyLoaded("DynamicallyLoadedBindings.g.cs", context);
    }
}
