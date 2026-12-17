using FFmpeg.AutoGen.CppSharpUnsafeGenerator.Definitions;
using System;
using System.Collections.Generic;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator.Generation;

internal sealed record GenerationContext
{
    public string Namespace { get; init; } = string.Empty;
    public string TypeName { get; init; } = string.Empty;
    public bool SuppressUnmanagedCodeSecurity { get; init; }
    public bool IsLegacyGenerationOn { get; init; }
    public Dictionary<string, int> LibraryVersionMap { get; init; } = [];
    public IDefinition[] Definitions { get; init; } = Array.Empty<IDefinition>();
    public Dictionary<string, InlineFunctionDefinition> ExistingInlineFunctionMap { get; init; } = [];

    /// <summary>
    ///     Callbacks that also get a byte* delegate (&lt;name&gt;_str) on every target framework, so code on
    ///     netstandard, which has no function pointer conversion, can skip the string marshalling too.
    /// </summary>
    public HashSet<string> PointerDelegateNames { get; init; } = [];
    public string SolutionDir { get; init; } = string.Empty;
    public string OutputDir { get; init; } = string.Empty;
    public string FileHeader { get; init; } = string.Empty;
}
