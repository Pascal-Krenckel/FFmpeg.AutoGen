using CppSharp.AST;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator.Processing;

internal class MacroProcessor
{
    private readonly ProcessingContext _context;
    private readonly Dictionary<string, string> _sourceCache = [];

    public MacroProcessor(ProcessingContext context) => _context = context;

    public void Process(TranslationUnit translationUnit)
    {
        foreach (MacroDefinition macro in translationUnit.PreprocessedEntities.OfType<MacroDefinition>()
                     .Where(x => !string.IsNullOrWhiteSpace(x.Expression)))
        {
            Definitions.MacroDefinition macroDefinition = new()
            {
                Name = macro.Name,
                Expression = macro.Expression,
                SourceExpression = macro.Expression,
                IsFunctionLike = IsFunctionLike(translationUnit, macro.Name)
            };
            _context.AddDefinition(macroDefinition);
        }
    }

    /// <summary>
    /// CppSharp only gives the text after the macro name, so "#define A(x) ..." and "#define A (x) ..." look the same.
    /// Looks the #define up in the header to tell them apart.
    /// </summary>
    private bool? IsFunctionLike(TranslationUnit translationUnit, string name)
    {
        string source = GetSource(translationUnit.FilePath);
        if (source == null)
            return null;

        Match match = Regex.Match(source, $@"^[ \t]*#[ \t]*define[ \t]+{Regex.Escape(name)}(?:(?<paren>\()|(?=[ \t\r\n/\\]|$))", RegexOptions.Multiline);
        return match.Success ? match.Groups["paren"].Success : null;
    }

    private string GetSource(string path)
    {
        if (string.IsNullOrEmpty(path))
            return null;

        if (!_sourceCache.TryGetValue(path, out string source))
        {
            source = File.Exists(path) ? File.ReadAllText(path) : null;
            _sourceCache[path] = source;
        }

        return source;
    }
}
