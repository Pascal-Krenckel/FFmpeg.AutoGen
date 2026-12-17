using FFmpeg.AutoGen.ClangMacroParser.Expressions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator.Processing;

/// <summary>The C# types a translated macro expression can have.</summary>
internal enum MacroValueType
{
    Bool,
    Char,
    Int,
    UInt,
    Long,
    ULong,
    Float,
    Double,
    String
}

/// <summary>
/// Translates the body of a function-like macro into a C# expression for given parameter types.
/// Follows C semantics: the usual arithmetic conversions decide the type of an operation, conditions are
/// compared against zero, comparisons give an int when used as a number, and unsigned negation wraps.
/// Casts are inserted wherever C# would not convert implicitly. Throws <see cref="NotSupportedException"/>
/// when the body can't be expressed in C# for the given parameter type.
/// </summary>
internal sealed class MacroFunctionTranslator
{
    private readonly IReadOnlyDictionary<string, MacroValueType> _parameters;
    private readonly Func<string, (string Code, MacroValueType Type)?> _resolveVariable;
    private readonly Func<string, MacroValueType?> _resolveCall;
    private readonly Func<string, MacroValueType?> _resolveCastType;

    /// <param name="parameters">Parameter names and their types.</param>
    /// <param name="resolveVariable">Resolves an identifier that is not a parameter, e.g. another macro constant or an enum item.</param>
    /// <param name="resolveCall">Gives the return type of a callable helper, e.g. MKTAG.</param>
    /// <param name="resolveCastType">Maps a C type name used in a cast to a value type.</param>
    public MacroFunctionTranslator(
        IReadOnlyDictionary<string, MacroValueType> parameters,
        Func<string, (string Code, MacroValueType Type)?> resolveVariable,
        Func<string, MacroValueType?> resolveCall,
        Func<string, MacroValueType?> resolveCastType)
    {
        _parameters = parameters;
        _resolveVariable = resolveVariable;
        _resolveCall = resolveCall;
        _resolveCastType = resolveCastType;
    }

    public (string Code, MacroValueType Type) Translate(IExpression expression)
    {
        Typed result = Visit(expression);
        // C has no char typed results, a char constant is an int
        return result.Type == MacroValueType.Char ? (ConvertTo(result, MacroValueType.Int).Code, MacroValueType.Int) : (result.Code, result.Type);
    }

    public static string ToCSharp(MacroValueType type) => type switch
    {
        MacroValueType.Bool => "bool",
        MacroValueType.Char => "char",
        MacroValueType.Int => "int",
        MacroValueType.UInt => "uint",
        MacroValueType.Long => "long",
        MacroValueType.ULong => "ulong",
        MacroValueType.Float => "float",
        MacroValueType.Double => "double",
        MacroValueType.String => "string",
        _ => throw new ArgumentOutOfRangeException(nameof(type))
    };

    public static MacroValueType? FromCSharp(string typeName) => typeName switch
    {
        "bool" => MacroValueType.Bool,
        "char" => MacroValueType.Char,
        "int" => MacroValueType.Int,
        "uint" => MacroValueType.UInt,
        "long" => MacroValueType.Long,
        "ulong" => MacroValueType.ULong,
        "float" => MacroValueType.Float,
        "double" => MacroValueType.Double,
        "string" => MacroValueType.String,
        _ => null
    };

    private readonly record struct Typed(string Code, MacroValueType Type, bool IsNonNegativeConstant = false);

    private Typed Visit(IExpression expression) => expression switch
    {
        ConstantExpression e => Constant(e.Value),
        VariableExpression e => Variable(e.Name),
        UnaryExpression e => Unary(e),
        BinaryExpression e => Binary(e),
        ConditionalExpression e => Conditional(e),
        CastExpression e => Cast(e),
        CallExpression e => Call(e),
        _ => throw new NotSupportedException()
    };

    private static Typed Constant(object value) => value switch
    {
        int i => new Typed(i.ToString(CultureInfo.InvariantCulture), MacroValueType.Int, i >= 0),
        uint u => new Typed($"{u.ToString(CultureInfo.InvariantCulture)}U", MacroValueType.UInt, true),
        long l => new Typed($"{l.ToString(CultureInfo.InvariantCulture)}L", MacroValueType.Long, l >= 0),
        ulong ul => new Typed($"{ul.ToString(CultureInfo.InvariantCulture)}UL", MacroValueType.ULong, true),
        double d => new Typed($"{d.ToString("R", CultureInfo.InvariantCulture)}D", MacroValueType.Double),
        float f => new Typed($"{f.ToString("R", CultureInfo.InvariantCulture)}F", MacroValueType.Float),
        char c => new Typed(c >= ' ' && c < 127 && c != '\'' && c != '\\' ? $"'{c}'" : $"'\\u{(int)c:x4}'", MacroValueType.Char, true),
        string s => new Typed($"\"{s.Replace("\\", "\\\\").Replace("\"", "\\\"")}\"", MacroValueType.String),
        _ => throw new NotSupportedException()
    };

    private Typed Variable(string name)
    {
        if (_parameters.TryGetValue(name, out MacroValueType type))
            return new Typed($"@{name}", type);

        (string Code, MacroValueType Type)? resolved = _resolveVariable(name);
        return resolved == null
            ? throw new NotSupportedException($"Unknown identifier {name}.")
            : new Typed(resolved.Value.Code, resolved.Value.Type);
    }

    private Typed Unary(UnaryExpression e)
    {
        Typed operand = Visit(e.Operand);

        switch (e.OperationType)
        {
            case OperationType.Not:
                return new Typed($"!{ToBool(operand).Code}", MacroValueType.Bool);
            case OperationType.Complement:
            {
                Typed value = Promote(operand);
                if (!IsIntegral(value.Type)) throw new NotSupportedException("~ needs an integer.");
                return new Typed($"(~{value.Code})", value.Type);
            }
            case OperationType.Add:
                return Promote(operand);
            case OperationType.Subtract:
            {
                Typed value = Promote(operand);
                if (!IsNumeric(value.Type)) throw new NotSupportedException("- needs a number.");
                // C wraps unsigned negation, C# would widen uint to long and reject ulong
                return value.Type switch
                {
                    MacroValueType.UInt => new Typed($"(0U - {value.Code})", value.Type),
                    MacroValueType.ULong => new Typed($"(0UL - {value.Code})", value.Type),
                    _ => new Typed($"(-{value.Code})", value.Type)
                };
            }
            default:
                throw new NotSupportedException();
        }
    }

    private Typed Binary(BinaryExpression e)
    {
        Typed left = Visit(e.Left);
        Typed right = Visit(e.Right);
        OperationType op = e.OperationType;
        string symbol = op.ToOperationTypeString();

        if (op.IsConditional())
            return new Typed($"({ToBool(left).Code} {symbol} {ToBool(right).Code})", MacroValueType.Bool);

        if (op.IsShift())
        {
            Typed value = Promote(left);
            Typed count = Promote(right);
            if (!IsIntegral(value.Type) || !IsIntegral(count.Type)) throw new NotSupportedException("Shifts need integers.");
            return new Typed($"({value.Code} {symbol} {ConvertTo(count, MacroValueType.Int).Code})", value.Type);
        }

        if (op == OperationType.TokenConcat)
            throw new NotSupportedException("## outside of a macro body.");

        MacroValueType common = CommonType(Promote(left), Promote(right));
        if ((op.IsBitwise() || op == OperationType.Modulo) && !IsIntegral(common))
            throw new NotSupportedException($"{symbol} needs integers.");

        string code = $"({ConvertTo(left, common).Code} {symbol} {ConvertTo(right, common).Code})";
        return op.IsComparison() ? new Typed(code, MacroValueType.Bool) : new Typed(code, common);
    }

    private Typed Conditional(ConditionalExpression e)
    {
        Typed condition = ToBool(Visit(e.Condition));
        Typed whenTrue = Visit(e.WhenTrue);
        Typed whenFalse = Visit(e.WhenFalse);

        MacroValueType type = whenTrue.Type == MacroValueType.Bool && whenFalse.Type == MacroValueType.Bool
            ? MacroValueType.Bool
            : whenTrue.Type == MacroValueType.String && whenFalse.Type == MacroValueType.String
                ? MacroValueType.String
                : CommonType(Promote(whenTrue), Promote(whenFalse));

        return new Typed($"({condition.Code} ? {ConvertTo(whenTrue, type).Code} : {ConvertTo(whenFalse, type).Code})", type);
    }

    private Typed Cast(CastExpression e)
    {
        MacroValueType type = _resolveCastType(e.TargetType) ?? throw new NotSupportedException($"Unknown cast type {e.TargetType}.");
        Typed operand = Visit(e.Operand);
        if (!IsNumeric(type)) throw new NotSupportedException($"Cast to {e.TargetType} is not supported.");
        return new Typed($"(({ToCSharp(type)}){Promote(operand).Code})", type);
    }

    private Typed Call(CallExpression e)
    {
        MacroValueType type = _resolveCall(e.Name) ?? throw new NotSupportedException($"Unknown function {e.Name}.");
        string arguments = string.Join(", ", e.Arguments.Select(a => Visit(a).Code));
        return new Typed($"{e.Name}({arguments})", type);
    }

    private static bool IsIntegral(MacroValueType type) =>
        type is MacroValueType.Int or MacroValueType.UInt or MacroValueType.Long or MacroValueType.ULong or MacroValueType.Char;

    private static bool IsNumeric(MacroValueType type) =>
        IsIntegral(type) || type is MacroValueType.Float or MacroValueType.Double;

    /// <summary>Integer promotion: bool and char become int.</summary>
    private static Typed Promote(Typed value) => value.Type switch
    {
        MacroValueType.Bool => new Typed($"({value.Code} ? 1 : 0)", MacroValueType.Int, true),
        MacroValueType.Char => new Typed($"((int){value.Code})", MacroValueType.Int, value.IsNonNegativeConstant),
        MacroValueType.String => throw new NotSupportedException("Strings can't be used as numbers."),
        _ => value
    };

    /// <summary>The usual arithmetic conversions of C (with 64 bit long long).</summary>
    private static MacroValueType CommonType(Typed left, Typed right)
    {
        MacroValueType l = left.Type, r = right.Type;
        if (l == r) return l;
        if (l == MacroValueType.Double || r == MacroValueType.Double) return MacroValueType.Double;
        if (l == MacroValueType.Float || r == MacroValueType.Float) return MacroValueType.Float;
        if (l == MacroValueType.ULong || r == MacroValueType.ULong) return MacroValueType.ULong;
        if (l == MacroValueType.Long || r == MacroValueType.Long) return MacroValueType.Long;
        return MacroValueType.UInt; // int with uint
    }

    private static Typed ToBool(Typed value) => value.Type switch
    {
        MacroValueType.Bool => value,
        MacroValueType.String => throw new NotSupportedException("Strings can't be conditions."),
        _ => new Typed($"({value.Code} != 0)", MacroValueType.Bool)
    };

    private static Typed ConvertTo(Typed value, MacroValueType type)
    {
        if (value.Type == type) return value;
        if (type == MacroValueType.Bool) return ToBool(value);
        if (type == MacroValueType.String) throw new NotSupportedException("Only strings convert to strings.");

        Typed promoted = Promote(value);
        if (promoted.Type == type) return promoted;

        // a plain non-negative int literal just gets the matching suffix: 0 -> 0U, 0L, 0UL, 0D
        if (promoted.Type == MacroValueType.Int && promoted.IsNonNegativeConstant && promoted.Code.All(char.IsDigit))
        {
            string suffix = type switch
            {
                MacroValueType.UInt => "U",
                MacroValueType.Long => "L",
                MacroValueType.ULong => "UL",
                MacroValueType.Float => "F",
                MacroValueType.Double => "D",
                _ => null
            };
            if (suffix != null) return new Typed(promoted.Code + suffix, type, true);
        }

        return new Typed($"(({ToCSharp(type)}){promoted.Code})", type, promoted.IsNonNegativeConstant);
    }
}
