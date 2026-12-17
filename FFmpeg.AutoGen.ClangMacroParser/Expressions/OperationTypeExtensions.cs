using System;
using System.Collections.Generic;

namespace FFmpeg.AutoGen.ClangMacroParser.Expressions
{
    public static class OperationTypeExtensions
    {
        // http://en.cppreference.com/w/c/language/operator_precedence
        // A lower number binds tighter. ## is a preprocessor operator and binds tightest.
        private static readonly Dictionary<OperationType, int> OperationPrecedence = new()
        {
            { OperationType.TokenConcat, 1 },
            { OperationType.Not, 2 },
            { OperationType.Complement, 2 },
            { OperationType.Multiply, 3 },
            { OperationType.Divide, 3 },
            { OperationType.Modulo, 3 },
            { OperationType.Add, 4 },
            { OperationType.Subtract, 4 },
            { OperationType.LeftShift, 5 },
            { OperationType.RightShift, 5 },
            { OperationType.GreaterThanOrEqual, 6 },
            { OperationType.GreaterThan, 6 },
            { OperationType.LessThan, 6 },
            { OperationType.LessThanOrEqual, 6 },
            { OperationType.Equal, 7 },
            { OperationType.NotEqual, 7 },
            { OperationType.And, 8 },
            { OperationType.ExclusiveOr, 9 },
            { OperationType.Or, 10 },
            { OperationType.AndAlso, 11 },
            { OperationType.OrElse, 12 }
        };

        /// <summary>Precedence of unary operators and casts.</summary>
        public const int UnaryPrecedence = 2;

        /// <summary>Precedence of the conditional (ternary) operator.</summary>
        public const int ConditionalPrecedence = 13;

        /// <summary>The loosest binding binary operator precedence.</summary>
        public const int LowestBinaryPrecedence = 12;

        public static int GetPrecedence(this OperationType operationType) => OperationPrecedence[operationType];

        public static bool TryGetBinaryOperationType(string value, out OperationType operationType)
        {
            switch (value)
            {
                case "+": operationType = OperationType.Add; return true;
                case "/": operationType = OperationType.Divide; return true;
                case "%": operationType = OperationType.Modulo; return true;
                case "*": operationType = OperationType.Multiply; return true;
                case "-": operationType = OperationType.Subtract; return true;
                case "&": operationType = OperationType.And; return true;
                case "|": operationType = OperationType.Or; return true;
                case "^": operationType = OperationType.ExclusiveOr; return true;
                case "<<": operationType = OperationType.LeftShift; return true;
                case ">>": operationType = OperationType.RightShift; return true;
                case "&&": operationType = OperationType.AndAlso; return true;
                case "||": operationType = OperationType.OrElse; return true;
                case "==": operationType = OperationType.Equal; return true;
                case "!=": operationType = OperationType.NotEqual; return true;
                case ">=": operationType = OperationType.GreaterThanOrEqual; return true;
                case ">": operationType = OperationType.GreaterThan; return true;
                case "<": operationType = OperationType.LessThan; return true;
                case "<=": operationType = OperationType.LessThanOrEqual; return true;
                case "##": operationType = OperationType.TokenConcat; return true;
                default:
                    operationType = default;
                    return false;
            }
        }

        public static bool TryGetUnaryOperationType(string value, out OperationType operationType)
        {
            switch (value)
            {
                case "-": operationType = OperationType.Subtract; return true;
                case "+": operationType = OperationType.Add; return true;
                case "!": operationType = OperationType.Not; return true;
                case "~": operationType = OperationType.Complement; return true;
                default:
                    operationType = default;
                    return false;
            }
        }

        /// <summary>Maps a binary operator token to its operation type.</summary>
        public static OperationType ToOperationType(this string value) =>
            TryGetBinaryOperationType(value, out var operationType) ? operationType
            : TryGetUnaryOperationType(value, out operationType) ? operationType
            : throw new ArgumentOutOfRangeException(nameof(value));

        public static string ToOperationTypeString(this OperationType operationType)
        {
            switch (operationType)
            {
                case OperationType.Add: return "+";
                case OperationType.Divide: return "/";
                case OperationType.Modulo: return "%";
                case OperationType.Multiply: return "*";
                case OperationType.Subtract: return "-";
                case OperationType.And: return "&";
                case OperationType.Or: return "|";
                case OperationType.ExclusiveOr: return "^";
                case OperationType.LeftShift: return "<<";
                case OperationType.RightShift: return ">>";
                case OperationType.AndAlso: return "&&";
                case OperationType.OrElse: return "||";
                case OperationType.Equal: return "==";
                case OperationType.NotEqual: return "!=";
                case OperationType.GreaterThanOrEqual: return ">=";
                case OperationType.GreaterThan: return ">";
                case OperationType.LessThan: return "<";
                case OperationType.LessThanOrEqual: return "<=";
                case OperationType.TokenConcat: return "##";
                case OperationType.Not: return "!";
                case OperationType.Complement: return "~";

                default:
                    throw new ArgumentOutOfRangeException(nameof(operationType));
            }
        }

        public static bool IsArithmetic(this OperationType operationType)
            => operationType == OperationType.Add ||
               operationType == OperationType.Divide ||
               operationType == OperationType.Modulo ||
               operationType == OperationType.Multiply ||
               operationType == OperationType.Subtract;

        public static bool IsBitwise(this OperationType operationType)
            => operationType == OperationType.And ||
               operationType == OperationType.Or ||
               operationType == OperationType.ExclusiveOr;

        public static bool IsShift(this OperationType operationType)
            => operationType == OperationType.LeftShift ||
               operationType == OperationType.RightShift;

        public static bool IsConditional(this OperationType operationType)
            => operationType == OperationType.AndAlso ||
               operationType == OperationType.OrElse;

        public static bool IsComparison(this OperationType operationType)
            => operationType == OperationType.Equal ||
               operationType == OperationType.NotEqual ||
               operationType == OperationType.GreaterThan ||
               operationType == OperationType.GreaterThanOrEqual ||
               operationType == OperationType.LessThan ||
               operationType == OperationType.LessThanOrEqual;
    }
}
