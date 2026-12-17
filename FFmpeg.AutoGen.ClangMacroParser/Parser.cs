using System;
using System.Collections.Generic;
using System.Linq;
using FFmpeg.AutoGen.ClangMacroParser.Expressions;
using FFmpeg.AutoGen.ClangMacroParser.Tokenization;

namespace FFmpeg.AutoGen.ClangMacroParser
{
    /// <summary>
    /// Parses the replacement list of an object-like C macro into an expression tree.
    /// Supports constants, identifiers, calls, casts, unary (<c>- + ! ~</c>), binary operators with C precedence,
    /// the ternary operator, <c>sizeof</c> and <c>##</c>.
    /// Throws <see cref="NotSupportedException"/> for anything else, including trailing tokens.
    /// </summary>
    public static class Parser
    {
        private static readonly HashSet<string> TypeKeywords = new()
        {
            "char", "short", "int", "long", "float", "double", "signed", "unsigned", "void", "_Bool",
            "const", "volatile", "struct", "enum", "union"
        };

        public static IExpression Parse(string expression) => Parse(Tokenizer.Tokenize(expression).ToArray());

        public static IExpression Parse(IReadOnlyList<Token> tokens)
        {
            if (tokens.Count == 0) throw new NotSupportedException("Empty expression.");

            var state = new State(tokens);
            var result = state.Expression();
            if (state.CanRead()) throw new NotSupportedException($"Unexpected token '{state.Current().Spelling}' at position {state.Current().StartPosition}.");
            return result;
        }

        private sealed class State
        {
            private readonly IReadOnlyList<Token> _tokens;
            private int _i;

            public State(IReadOnlyList<Token> tokens) => _tokens = tokens;

            public bool CanRead(int offset = 0) => _i + offset < _tokens.Count;

            public Token Current() => Peek(0);

            private Token Peek(int offset) =>
                _i + offset < _tokens.Count ? _tokens[_i + offset] : throw new NotSupportedException("Unexpected end of expression.");

            private Token Read()
            {
                var token = Current();
                _i++;
                return token;
            }

            private void ExpectPunctuator(string value)
            {
                if (!CanRead() || !Current().IsPunctuator(value))
                    throw new NotSupportedException($"Expected '{value}'.");
                _i++;
            }

            public IExpression Expression() => Conditional();

            private IExpression Conditional()
            {
                var condition = Binary(OperationTypeExtensions.LowestBinaryPrecedence);
                if (!CanRead() || !Current().IsOperator("?")) return condition;

                Read();
                var whenTrue = Expression();
                if (!CanRead() || !Current().IsOperator(":")) throw new NotSupportedException("Expected ':' in conditional expression.");
                Read();
                var whenFalse = Conditional();
                return new ConditionalExpression(condition, whenTrue, whenFalse);
            }

            // Precedence climbing: parses binary operators whose precedence is at most maxPrecedence (lower binds tighter).
            private IExpression Binary(int maxPrecedence)
            {
                var left = Unary();

                while (CanRead() && Current().IsOperator() &&
                       OperationTypeExtensions.TryGetBinaryOperationType(Current().Value, out var operationType))
                {
                    var precedence = operationType.GetPrecedence();
                    if (precedence > maxPrecedence) break;

                    Read();
                    var right = Binary(precedence - 1); // left associative
                    left = new BinaryExpression(left, operationType, right);
                }

                return left;
            }

            private IExpression Unary()
            {
                var t = Current();

                if (t.IsOperator() && OperationTypeExtensions.TryGetUnaryOperationType(t.Value, out var operationType))
                {
                    Read();
                    return new UnaryExpression(operationType, Unary());
                }

                if (t.IsOperator()) throw new NotSupportedException($"Operator '{t.Value}' is not supported here.");

                if (TryReadCastType(out var targetType))
                {
                    if (CanRead() && Current().IsPunctuator("{"))
                        throw new NotSupportedException("Compound literals are not supported.");
                    return new CastExpression(targetType, Unary());
                }

                return Primary();
            }

            private IExpression Primary()
            {
                var t = Current();

                if (t.IsPunctuator("("))
                {
                    Read();
                    var inner = Expression();
                    ExpectPunctuator(")");
                    return inner;
                }

                if (t.IsConstant()) return Constant();

                if (t.IsKeyword("sizeof")) return SizeOf();

                if (t.IsIdentifier())
                {
                    Read();
                    if (CanRead() && Current().IsPunctuator("(")) return new CallExpression(t.Value, Arguments());
                    return new VariableExpression(t.Value);
                }

                throw new NotSupportedException($"Unexpected token '{t.Spelling}'.");
            }

            private IExpression Constant()
            {
                var t = Read();

                switch (t.TokenType)
                {
                    case TokenType.Number:
                        return new ConstantExpression(NumberParser.Parse(t.Value));
                    case TokenType.Char:
                        if (t.Value.Length != 1) throw new NotSupportedException($"Multi-character constant {t.Spelling} is not supported.");
                        return new ConstantExpression(t.Value[0]);
                    case TokenType.String:
                    {
                        // adjacent string literals are concatenated: "a" "b" -> "ab"
                        var value = t.Value;
                        while (CanRead() && Current().IsString()) value += Read().Value;
                        return new ConstantExpression(value);
                    }
                    default:
                        throw new NotSupportedException();
                }
            }

            private IExpression SizeOf()
            {
                Read();
                if (TryReadCastType(out var typeName))
                    return new CallExpression("sizeof", new IExpression[] { new VariableExpression(typeName) });
                return new CallExpression("sizeof", new[] { Unary() });
            }

            private IEnumerable<IExpression> Arguments()
            {
                ExpectPunctuator("(");
                var args = new List<IExpression>();

                if (CanRead() && Current().IsPunctuator(")"))
                {
                    Read();
                    return args;
                }

                while (true)
                {
                    args.Add(Expression());
                    if (CanRead() && Current().IsPunctuator(","))
                    {
                        Read();
                        continue;
                    }

                    ExpectPunctuator(")");
                    return args;
                }
            }

            /// <summary>
            /// Detects <c>( type-name )</c> at the current position. C can't be parsed without knowing which identifiers
            /// are types, so a parenthesized single identifier is only treated as a cast when it looks like a type
            /// (ends with _t) or when the token after it can only start an operand.
            /// </summary>
            private bool TryReadCastType(out string typeName)
            {
                typeName = string.Empty;
                if (!CanRead() || !Current().IsPunctuator("(")) return false;

                var j = 1;
                var words = new List<string>();
                while (CanRead(j) && (Peek(j).IsIdentifier() || (Peek(j).IsKeyword() && TypeKeywords.Contains(Peek(j).Value))))
                {
                    words.Add(Peek(j).Value);
                    j++;
                }

                var pointers = 0;
                while (CanRead(j) && Peek(j).IsOperator("*"))
                {
                    pointers++;
                    j++;
                }

                if (words.Count == 0 || !CanRead(j) || !Peek(j).IsPunctuator(")")) return false;

                var isCast = words.Count > 1 || pointers > 0 || TypeKeywords.Contains(words[0]) || words[0].EndsWith("_t", StringComparison.Ordinal);

                if (!isCast && CanRead(j + 1))
                {
                    var next = Peek(j + 1);
                    isCast = next.IsIdentifier() || next.IsConstant() || next.IsKeyword("sizeof") || next.IsPunctuator("(") ||
                             next.IsPunctuator("{") || next.IsOperator("!") || next.IsOperator("~");
                }

                if (!isCast) return false;

                typeName = string.Join(" ", words) + new string('*', pointers);
                _i += j + 1;
                return true;
            }
        }
    }
}
