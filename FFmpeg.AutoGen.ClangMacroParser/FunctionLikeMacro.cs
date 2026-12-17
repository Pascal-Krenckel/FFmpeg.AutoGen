using System;
using System.Collections.Generic;
using System.Linq;
using FFmpeg.AutoGen.ClangMacroParser.Tokenization;

namespace FFmpeg.AutoGen.ClangMacroParser
{
    /// <summary>A function-like macro such as <c>#define FFMAX(a, b) ((a) &gt; (b) ? (a) : (b))</c>.</summary>
    public sealed class FunctionLikeMacro
    {
        public const string VariadicParameterName = "__VA_ARGS__";

        public FunctionLikeMacro(string name, IReadOnlyList<string> parameters, bool isVariadic, IReadOnlyList<Token> body)
        {
            Name = name;
            Parameters = parameters;
            IsVariadic = isVariadic;
            Body = body;
        }

        public string Name { get; }

        /// <summary>The named parameters. A variadic macro additionally accepts <c>__VA_ARGS__</c>.</summary>
        public IReadOnlyList<string> Parameters { get; }

        public bool IsVariadic { get; }

        /// <summary>The replacement list.</summary>
        public IReadOnlyList<Token> Body { get; }

        /// <summary>
        /// Tries to read a function-like macro from the text that follows the macro name in its <c>#define</c>,
        /// e.g. <c>(a, b) ((a) &gt; (b) ? (a) : (b))</c>.
        /// </summary>
        /// <param name="name">The macro name.</param>
        /// <param name="definition">The definition text after the name, starting with the parameter list.</param>
        /// <param name="isFunctionLike">
        /// Whether the <c>#define</c> is known to be function-like, i.e. the name is directly followed by <c>(</c>.
        /// Pass <c>null</c> when this is unknown; the text alone is then ambiguous (<c>#define A (x)</c> vs <c>#define A(x)</c>),
        /// so a single parameter only counts when it is used in the body.
        /// </param>
        public static bool TryParse(string name, string definition, bool? isFunctionLike, out FunctionLikeMacro? macro)
        {
            macro = null;
            if (isFunctionLike == false) return false;

            Token[] tokens;
            try
            {
                tokens = Tokenizer.Tokenize(definition).ToArray();
            }
            catch (NotSupportedException)
            {
                return false;
            }

            if (tokens.Length == 0 || !tokens[0].IsPunctuator("(")) return false;

            var parameters = new List<string>();
            var isVariadic = false;
            var i = 1;

            if (i < tokens.Length && tokens[i].IsPunctuator(")"))
            {
                i++;
            }
            else
            {
                while (true)
                {
                    if (i >= tokens.Length) return false;

                    if (tokens[i].IsOperator("..."))
                    {
                        isVariadic = true;
                        i++;
                    }
                    else if (tokens[i].IsIdentifier() && !tokens[i].Value.Contains('.'))
                    {
                        parameters.Add(tokens[i].Value);
                        i++;
                        // GNU named variadic parameter: args...
                        if (i < tokens.Length && tokens[i].IsOperator("..."))
                        {
                            isVariadic = true;
                            i++;
                        }
                    }
                    else
                    {
                        return false;
                    }

                    if (i < tokens.Length && tokens[i].IsPunctuator(")"))
                    {
                        i++;
                        break;
                    }

                    if (isVariadic || i >= tokens.Length || !tokens[i].IsPunctuator(",")) return false;
                    i++;
                }
            }

            var body = tokens.Skip(i).ToArray();

            if (isFunctionLike == null && parameters.Count == 1 && !isVariadic)
            {
                // "(x) ..." is only a parameter list when x is referenced in the rest of the definition.
                var parameter = parameters[0];
                if (!body.Any(t => t.IsIdentifier(parameter))) return false;
            }

            macro = new FunctionLikeMacro(name, parameters, isVariadic, body);
            return true;
        }

        public override string ToString() =>
            $"{Name}({string.Join(", ", IsVariadic ? Parameters.Concat(new[] { "..." }) : Parameters)}) {string.Join(" ", Body.Select(t => t.Spelling))}";
    }
}
