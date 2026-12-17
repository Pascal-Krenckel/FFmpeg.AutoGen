using CommandLine;
using System;
using System.IO;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator;

/// <summary>
///     Command line options.
/// </summary>
public class CliOptions
{
    [Option('n',
        "namespace",
        Default = "FFmpeg.AutoGen",
        HelpText = "The namespace that will contain the generated symbols.")]
    public string Namespace { get; set; }

    [Option('t',
        "type",
        Default = "ffmpeg",
        HelpText = "The name of the type that contains the FFmpeg unmanaged method calls.")]
    public string TypeName { get; set; }

    /// <summary>
    ///     See http://ybeernet.blogspot.ro/2011/03/techniques-of-calling-unmanaged-code.html.
    /// </summary>
    [Option('f',
        "SuppressUnmanagedCodeSecurity",
        HelpText = "Add the [SuppressUnmanagedCodeSecurity] attribute to unmanaged method calls " +
                   "(faster invocation).")]
    public bool SuppressUnmanagedCodeSecurity { get; set; }

    [Option('i',
        "input",
        Required = false,
        HelpText = "The path to the directory that contains the FFmpeg header and binary files " +
                   "(must have the default structure).")]
    public string FFmpegDir { get; set; }

    [Option('h',
        "headers",
        Required = false,
        HelpText = "The path to the directory that contains the FFmpeg header files.")]
    public string FFmpegIncludesDir { get; set; }

    [Option('b',
        "bin",
        Required = false,
        HelpText = "The path to the directory that contains the FFmpeg binaries.")]
    public string FFmpegBinDir { get; set; }

    [Option('s',
        "output",
        Required = false,
        HelpText = "The path to the solution directory.")]
    public string SolutionDir { get; set; }

    [Option('v',
        HelpText = "Print details during execution.")]
    public bool Verbose { get; set; }

    [Option("fileHeader",
        HelpText = "Optional string to use as header for generated files.")]
    public string FileHeader { get; set; }

    [Option("noCustomStringMarshal",
        Default = false,
        HelpText = "Don't use custom string marshallers; all strings are marshalled as UnmanagedType.LPUTF8Str regardless of .NET target framework.")]
    public bool NoCustomStringMarshal { get; set; }

    [Option("cuda", Default = null, HelpText = "Path to cuda include dir")]
    public string Cuda { get; set; }

    [Option("opencl", Default = null, HelpText = "Path to opencl include dir (may be same as cuda)")]
    public string OpenCL { get; set; }

    [Option("vulkan", Default = null, HelpText = "Path to vulkan include dir")]
    public string Vulkan { get; set; }

    [Option("windows-headers", Default = null,
        HelpText = "Only when not running on Windows: path to the MinGW-w64 include dir used in place of the Windows SDK " +
                   "(default: /usr/x86_64-w64-mingw32/include or /usr/share/mingw-w64/include).")]
    public string WindowsHeaders { get; set; }

    public static CliOptions ParseArgumentsStrict(string[] args)
    {
        ParserResult<CliOptions> result = CommandLine.Parser.Default.ParseArguments<CliOptions>(args);
        CliOptions options = result.MapResult(x => x, x => new CliOptions());
        options.Normalize();
        return options;
    }

    private void Normalize()
    {
        // Support for the original path setup
        if (string.IsNullOrWhiteSpace(SolutionDir))
            SolutionDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "../../../../"));

        if (string.IsNullOrWhiteSpace(FFmpegDir) &&
            string.IsNullOrWhiteSpace(FFmpegIncludesDir) &&
            string.IsNullOrWhiteSpace(FFmpegBinDir))
            FFmpegDir = Path.Combine(SolutionDir, "FFmpeg");

        // If the FFmpegDir option is specified, it will take precedence
        if (!string.IsNullOrWhiteSpace(FFmpegDir))
        {
            FFmpegIncludesDir = Path.Combine(FFmpegDir, "include");
            FFmpegBinDir = Path.Combine(FFmpegDir, "bin/x64");
            FFmpegDir = null;
        }

        if (!OperatingSystem.IsWindows() && string.IsNullOrWhiteSpace(WindowsHeaders))
            WindowsHeaders = Array.Find(["/usr/x86_64-w64-mingw32/include", "/usr/share/mingw-w64/include"], Directory.Exists);

        // Fail if required options are not specified
        if (string.IsNullOrWhiteSpace(FFmpegBinDir))
        {
            Console.WriteLine("The path to the directory that contains " +
                              "the FFmpeg binaries is missing (specify it using -b or --bin).");
            Environment.Exit(1);
        }

        if (string.IsNullOrWhiteSpace(FFmpegIncludesDir))
        {
            Console.WriteLine("The path to the directory that contains " +
                              "the FFmpeg headers is missing (specify it using -h or --headers).");
            Environment.Exit(1);
        }

        // Check paths exist
        if (!Directory.Exists(FFmpegBinDir))
        {
            Console.WriteLine("The path to the directory that contains " +
                              "the FFmpeg binaries does not exist.");
            Environment.Exit(1);
        }

        if (!Directory.Exists(FFmpegIncludesDir))
        {
            Console.WriteLine("The path to the directory that contains " +
                              "the FFmpeg headers does not exist.");
            Environment.Exit(1);
        }
    }
}
