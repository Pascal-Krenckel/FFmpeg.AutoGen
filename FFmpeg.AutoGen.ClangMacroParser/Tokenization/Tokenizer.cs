using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace FFmpeg.AutoGen.ClangMacroParser.Tokenization
{
    public static class Tokenizer
    {
        // Longest first, so that matching picks the longest operator (maximal munch).
        private static readonly string[] Operators =
        {
            "...", "<<=", ">>=",
            "##", "<<", ">>", "<=", ">=", "==", "!=", "&&", "||", "->", "++", "--",
            "+=", "-=", "*=", "/=", "%=", "&=", "|=", "^=",
            "#", "+", "-", "*", "/", "%", "<", ">", "=", "|", "&", "^", "~", "!", "?", ":", "."
        };

        private const string Punctuators = ",()[]{};";

        private static readonly HashSet<string> Keywords = new()
        {
            "auto", "break", "case", "char", "const", "continue", "default", "do", "double", "else", "enum", "extern", "float",
            "for", "goto", "if", "inline", "int", "long", "register", "restrict", "return", "short", "signed", "sizeof", "static",
            "struct", "switch", "typedef", "union", "unsigned", "void", "volatile", "while", "_Bool"
        };

        public static IEnumerable<Token> Tokenize(string expression)
        {
            var tokens = new List<Token>();
            var i = 0;
            var n = expression.Length;

            bool CanRead(int offset = 0) => i + offset < n;
            char Peek(int offset = 0) => i + offset < n ? expression[i + offset] : '\0';

            while (CanRead())
            {
                var c = Peek();

                // whitespace and line continuations
                if (char.IsWhiteSpace(c) || c == '\\')
                {
                    i++;
                    continue;
                }

                // comments
                if (c == '/' && Peek(1) == '*')
                {
                    var end = expression.IndexOf("*/", i + 2, StringComparison.Ordinal);
                    i = end < 0 ? n : end + 2;
                    continue;
                }

                if (c == '/' && Peek(1) == '/')
                {
                    while (CanRead() && Peek() != '\n') i++;
                    continue;
                }

                var start = i;

                // numbers (a '.' only starts a number when followed by a digit)
                if (IsDigit(c) || (c == '.' && IsDigit(Peek(1))))
                {
                    ReadNumber(expression, ref i);

                    // Digit-prefixed identifiers such as 0BGR are used as macro arguments,
                    // e.g. AV_PIX_FMT_NE(0BGR, RGB0); they only make sense once pasted with ##.
                    if (CanRead() && IsIdentifierPart(Peek()))
                    {
                        while (CanRead() && IsIdentifierPart(Peek())) i++;
                        tokens.Add(Make(TokenType.Identifier, expression, start, i));
                    }
                    else
                    {
                        tokens.Add(Make(TokenType.Number, expression, start, i));
                    }

                    continue;
                }

                // wide/unicode char and string literal prefixes: L'x', u"x", U'x', u8"x"
                var prefixLength = GetLiteralPrefixLength(expression, i);
                if (prefixLength > 0)
                {
                    i += prefixLength;
                    tokens.Add(ReadQuoted(expression, ref i, start));
                    continue;
                }

                if (IsIdentifierStart(c))
                {
                    while (CanRead() && (IsIdentifierPart(Peek()) || Peek() == '.' && IsIdentifierStart(Peek(1)))) i++;
                    var value = expression.Substring(start, i - start);
                    tokens.Add(new Token(Keywords.Contains(value) ? TokenType.Keyword : TokenType.Identifier, value, start, i - start));
                    continue;
                }

                if (c == '"' || c == '\'')
                {
                    tokens.Add(ReadQuoted(expression, ref i, start));
                    continue;
                }

                if (Punctuators.IndexOf(c) >= 0)
                {
                    i++;
                    tokens.Add(Make(TokenType.Punctuator, expression, start, i));
                    continue;
                }

                var op = MatchOperator(expression, i);
                if (op != null)
                {
                    i += op.Length;
                    tokens.Add(Make(TokenType.Operator, expression, start, i));
                    continue;
                }

                throw new NotSupportedException($"Unexpected character '{c}' at position {i} in: {expression}");
            }

            return tokens;
        }

        private static Token Make(TokenType type, string source, int start, int end) =>
            new(type, source.Substring(start, end - start), start, end - start);

        private static bool IsDigit(char c) => c >= '0' && c <= '9';

        private static bool IsHexDigit(char c) => IsDigit(c) || (c >= 'a' && c <= 'f') || (c >= 'A' && c <= 'F');

        private static bool IsIdentifierStart(char c) => c == '_' || (c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z');

        private static bool IsIdentifierPart(char c) => IsIdentifierStart(c) || IsDigit(c);

        private static string? MatchOperator(string source, int i)
        {
            foreach (var op in Operators)
                if (string.CompareOrdinal(source, i, op, 0, op.Length) == 0)
                    return op;
            return null;
        }

        private static int GetLiteralPrefixLength(string source, int i)
        {
            bool QuoteAt(int index) => index < source.Length && (source[index] == '"' || source[index] == '\'');

            if (i + 2 < source.Length && source[i] == 'u' && source[i + 1] == '8' && QuoteAt(i + 2)) return 2;
            if ((source[i] == 'L' || source[i] == 'u' || source[i] == 'U') && QuoteAt(i + 1)) return 1;
            return 0;
        }

        private static void ReadNumber(string s, ref int i)
        {
            var n = s.Length;

            if (s[i] == '0' && i + 1 < n && (s[i + 1] == 'x' || s[i + 1] == 'X'))
            {
                i += 2;
                while (i < n && IsHexDigit(s[i])) i++;
            }
            else
            {
                while (i < n && IsDigit(s[i])) i++;
                if (i < n && s[i] == '.')
                {
                    i++;
                    while (i < n && IsDigit(s[i])) i++;
                }

                // exponent: e10, e+10, E-5
                if (i < n && (s[i] == 'e' || s[i] == 'E'))
                {
                    var j = i + 1;
                    if (j < n && (s[j] == '+' || s[j] == '-')) j++;
                    if (j < n && IsDigit(s[j]))
                    {
                        i = j;
                        while (i < n && IsDigit(s[i])) i++;
                    }
                }
            }

            // suffixes: u, l, ul, ull, f, d ...
            while (i < n && "uUlLfFdD".IndexOf(s[i]) >= 0) i++;
        }

        private static Token ReadQuoted(string s, ref int i, int start)
        {
            var quote = s[i];
            var type = quote == '"' ? TokenType.String : TokenType.Char;
            i++;

            var value = new StringBuilder();
            while (true)
            {
                if (i >= s.Length)
                    throw new NotSupportedException($"Unterminated {(type == TokenType.String ? "string" : "char")} literal in: {s}");

                var c = s[i];
                if (c == quote)
                {
                    i++;
                    break;
                }

                if (c == '\\')
                {
                    i++;
                    value.Append(ReadEscape(s, ref i));
                    continue;
                }

                value.Append(c);
                i++;
            }

            return new Token(type, value.ToString(), start, i - start, s.Substring(start, i - start));
        }

        private static char ReadEscape(string s, ref int i)
        {
            if (i >= s.Length) throw new NotSupportedException($"Unterminated escape sequence in: {s}");

            var c = s[i++];
            switch (c)
            {
                case 'n': return '\n';
                case 't': return '\t';
                case 'r': return '\r';
                case 'a': return '\a';
                case 'b': return '\b';
                case 'f': return '\f';
                case 'v': return '\v';
                case 'e': return '\u001b';
                case '\\':
                case '\'':
                case '"':
                case '?':
                    return c;
                case 'x':
                {
                    var start = i;
                    while (i < s.Length && IsHexDigit(s[i])) i++;
                    if (start == i) throw new NotSupportedException($"Invalid \\x escape in: {s}");
                    return (char)int.Parse(s.Substring(start, i - start), NumberStyles.HexNumber, CultureInfo.InvariantCulture);
                }
                default:
                    if (c >= '0' && c <= '7')
                    {
                        var value = c - '0';
                        for (var k = 0; k < 2 && i < s.Length && s[i] >= '0' && s[i] <= '7'; k++)
                            value = value * 8 + (s[i++] - '0');
                        return (char)value;
                    }

                    // unknown escapes keep the character, like most compilers do
                    return c;
            }
        }
    }
}
