using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using FFmpeg.AutoGen.ClangMacroParser.Tokenization;

namespace FFmpeg.AutoGen.ClangMacroParser
{
    /// <summary>
    /// Expands calls to function-like macros at token level, the way the C preprocessor does:
    /// arguments are macro-expanded before substitution unless they are operands of <c>#</c> or <c>##</c>,
    /// <c>#</c> stringifies, <c>##</c> pastes tokens, and a macro is not expanded again inside its own expansion.
    /// At the top level object-like macros and the macros in <c>keepAsCalls</c> are left alone, because they are
    /// generated as constants or hand written helpers. Inside macro arguments everything is expanded, as in C,
    /// so that e.g. <c>AV_STRINGIFY(LIBAVCODEC_VERSION)</c> stringifies the version number and not the name.
    /// </summary>
    public sealed class MacroExpander
    {
        private readonly IReadOnlyDictionary<string, FunctionLikeMacro> _macros;
        private readonly IReadOnlyDictionary<string, IReadOnlyList<Token>> _objectLikeMacros;
        private readonly HashSet<string> _keepAsCalls;

        public MacroExpander(IEnumerable<FunctionLikeMacro> macros)
            : this(macros, new Dictionary<string, IReadOnlyList<Token>>(), Enumerable.Empty<string>())
        {
        }

        /// <param name="macros">Function-like macros.</param>
        /// <param name="objectLikeMacros">Replacement lists of object-like macros, expanded inside macro arguments only.</param>
        /// <param name="keepAsCalls">Function-like macros that are not expanded at the top level.</param>
        public MacroExpander(IEnumerable<FunctionLikeMacro> macros, IReadOnlyDictionary<string, IReadOnlyList<Token>> objectLikeMacros, IEnumerable<string> keepAsCalls)
        {
            var map = new Dictionary<string, FunctionLikeMacro>();
            foreach (var macro in macros) map[macro.Name] = macro;
            _macros = map;
            _objectLikeMacros = objectLikeMacros;
            _keepAsCalls = new HashSet<string>(keepAsCalls);
        }

        public IReadOnlyList<Token> Expand(string expression) => Expand(Tokenizer.Tokenize(expression).ToArray());

        public IReadOnlyList<Token> Expand(IReadOnlyList<Token> tokens) => Expand(tokens, new HashSet<string>(), false);

        private List<Token> Expand(IReadOnlyList<Token> tokens, HashSet<string> disabled, bool inArgument)
        {
            var result = new List<Token>(tokens.Count);

            for (var i = 0; i < tokens.Count; i++)
            {
                var token = tokens[i];

                if (token.IsIdentifier() && !disabled.Contains(token.Value))
                {
                    if (_macros.TryGetValue(token.Value, out var macro) &&
                        (inArgument || !_keepAsCalls.Contains(macro.Name)) &&
                        i + 1 < tokens.Count && tokens[i + 1].IsPunctuator("("))
                    {
                        var arguments = ReadArguments(tokens, i + 1, out var end);
                        var substituted = Substitute(macro, arguments, disabled);

                        var nested = new HashSet<string>(disabled) { macro.Name };
                        result.AddRange(Expand(substituted, nested, inArgument));
                        i = end;
                        continue;
                    }

                    if (inArgument && _objectLikeMacros.TryGetValue(token.Value, out var replacement))
                    {
                        var nested = new HashSet<string>(disabled) { token.Value };
                        result.AddRange(Expand(replacement, nested, true));
                        continue;
                    }
                }

                result.Add(token);
            }

            return result;
        }

        /// <summary>Reads the comma separated, parenthesis balanced arguments of a call starting at the '(' at <paramref name="open"/>.</summary>
        private static List<List<Token>> ReadArguments(IReadOnlyList<Token> tokens, int open, out int close)
        {
            var arguments = new List<List<Token>> { new() };
            var depth = 0;

            for (var i = open + 1; i < tokens.Count; i++)
            {
                var t = tokens[i];

                if (t.IsPunctuator("(") || t.IsPunctuator("[") || t.IsPunctuator("{")) depth++;
                else if (t.IsPunctuator("]") || t.IsPunctuator("}")) depth--;
                else if (t.IsPunctuator(")"))
                {
                    if (depth == 0)
                    {
                        close = i;
                        return arguments;
                    }

                    depth--;
                }
                else if (t.IsPunctuator(",") && depth == 0)
                {
                    arguments.Add(new List<Token>());
                    continue;
                }

                arguments[arguments.Count - 1].Add(t);
            }

            throw new NotSupportedException("Unterminated macro call.");
        }

        private List<Token> Substitute(FunctionLikeMacro macro, List<List<Token>> arguments, HashSet<string> disabled)
        {
            // FOO() passes one empty argument, which is no argument for a macro without parameters
            if (macro.Parameters.Count == 0 && arguments.Count == 1 && arguments[0].Count == 0)
                arguments.Clear();

            var map = new Dictionary<string, List<Token>>();

            if (macro.IsVariadic)
            {
                if (arguments.Count < macro.Parameters.Count)
                    throw new NotSupportedException($"Macro {macro.Name} expects at least {macro.Parameters.Count} arguments.");

                var rest = arguments.Skip(macro.Parameters.Count).ToList();
                var variadic = new List<Token>();
                for (var k = 0; k < rest.Count; k++)
                {
                    if (k > 0) variadic.Add(new Token(TokenType.Punctuator, ",", 0, 1));
                    variadic.AddRange(rest[k]);
                }

                map[FunctionLikeMacro.VariadicParameterName] = variadic;
            }
            else if (arguments.Count != macro.Parameters.Count)
            {
                throw new NotSupportedException($"Macro {macro.Name} expects {macro.Parameters.Count} arguments but got {arguments.Count}.");
            }

            for (var k = 0; k < macro.Parameters.Count; k++) map[macro.Parameters[k]] = arguments[k];

            // First substitute parameters; ## markers are kept as null entries and resolved afterwards.
            var body = macro.Body;
            var items = new List<Token?>();

            for (var j = 0; j < body.Count; j++)
            {
                var t = body[j];

                if (t.IsOperator("#") && j + 1 < body.Count && body[j + 1].IsIdentifier() && map.TryGetValue(body[j + 1].Value, out var toStringify))
                {
                    items.Add(Stringify(toStringify));
                    j++;
                    continue;
                }

                if (t.IsOperator("##"))
                {
                    items.Add(null);
                    continue;
                }

                if (t.IsIdentifier() && map.TryGetValue(t.Value, out var argument))
                {
                    var isPasteOperand = (j > 0 && body[j - 1].IsOperator("##")) || (j + 1 < body.Count && body[j + 1].IsOperator("##"));
                    var replacement = isPasteOperand ? argument : Expand(argument, disabled, true);
                    items.AddRange(replacement.Select(x => (Token?)x));
                    continue;
                }

                items.Add(t);
            }

            return Paste(items);
        }

        private static List<Token> Paste(List<Token?> items)
        {
            var result = new List<Token>(items.Count);

            for (var k = 0; k < items.Count; k++)
            {
                if (items[k] != null)
                {
                    result.Add(items[k]!.Value);
                    continue;
                }

                // a ## b: paste the last emitted token with the next one. An empty argument on either side
                // acts as a placemarker, the other operand is then kept unchanged.
                var hasRight = k + 1 < items.Count && items[k + 1] != null;
                if (!hasRight) continue;

                var right = items[++k]!.Value;
                if (result.Count == 0)
                {
                    result.Add(right);
                    continue;
                }

                var left = result[result.Count - 1];
                var spelling = left.Spelling + right.Spelling;
                var pasted = Tokenizer.Tokenize(spelling).ToArray();
                if (pasted.Length != 1)
                {
                    // C pastes into preprocessing numbers such as "1.2." (AV_VERSION_DOT), which only make sense stringified
                    if (!IsPreprocessingNumber(spelling))
                        throw new NotSupportedException($"Pasting '{left.Spelling}' and '{right.Spelling}' does not give a valid token.");
                    pasted = new[] { new Token(TokenType.Number, spelling, 0, spelling.Length) };
                }

                result[result.Count - 1] = new Token(pasted[0].TokenType, pasted[0].Value, left.StartPosition, spelling.Length, pasted[0].Spelling);
            }

            return result;
        }

        private static bool IsPreprocessingNumber(string spelling) =>
            spelling.Length > 0 &&
            (char.IsDigit(spelling[0]) || (spelling[0] == '.' && spelling.Length > 1 && char.IsDigit(spelling[1]))) &&
            spelling.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '.');

        private static Token Stringify(List<Token> argument)
        {
            var text = new StringBuilder();
            for (var k = 0; k < argument.Count; k++)
            {
                // whitespace between tokens becomes a single space
                if (k > 0 && argument[k].StartPosition > argument[k - 1].EndPosition) text.Append(' ');
                text.Append(argument[k].Spelling);
            }

            var value = text.ToString();
            var spelling = "\"" + value.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"";
            return new Token(TokenType.String, value, 0, spelling.Length, spelling);
        }
    }
}
