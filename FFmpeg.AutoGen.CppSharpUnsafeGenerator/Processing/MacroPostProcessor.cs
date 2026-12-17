using FFmpeg.AutoGen.ClangMacroParser;
using FFmpeg.AutoGen.ClangMacroParser.Expressions;
using FFmpeg.AutoGen.ClangMacroParser.Tokenization;
using FFmpeg.AutoGen.CppSharpUnsafeGenerator.Definitions;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace FFmpeg.AutoGen.CppSharpUnsafeGenerator.Processing;

internal class MacroPostProcessor
{
    private static readonly Regex EolEscapeRegex =
        new(@"\\\s*[\r\n|\r|\n]\s*", RegexOptions.Compiled | RegexOptions.Multiline);

    private readonly ProcessingContext _context;
    private Dictionary<string, IExpression> _macroExpressionMap;

    // C type names that map directly to a C# type when used in a cast.
    private static readonly Dictionary<string, TypeOrAlias> BuiltinTypes = new()
    {
        { "int", typeof(int) },
        { "signed", typeof(int) },
        { "signed int", typeof(int) },
        { "int32_t", typeof(int) },
        { "unsigned", typeof(uint) },
        { "unsigned int", typeof(uint) },
        { "uint32_t", typeof(uint) },
        { "long long", typeof(long) },
        { "long long int", typeof(long) },
        { "signed long long", typeof(long) },
        { "int64_t", typeof(long) },
        { "unsigned long long", typeof(ulong) },
        { "unsigned long long int", typeof(ulong) },
        { "uint64_t", typeof(ulong) },
        { "float", typeof(float) },
        { "double", typeof(double) },
    };

    public MacroPostProcessor(ProcessingContext context) => _context = context;

    public void Process(IReadOnlyList<MacroDefinition> macros)
    {
        _macroExpressionMap = new Dictionary<string, IExpression>(macros.Count);

        // Function-like macros are not generated themselves, but they are expanded where object-like macros use them.
        var functionLikeMacros = new Dictionary<string, FunctionLikeMacro>();
        foreach (MacroDefinition macro in macros)
        {
            if (FunctionLikeMacro.TryParse(macro.Name, CleanUp(macro.SourceExpression), macro.IsFunctionLike, out FunctionLikeMacro functionLikeMacro))
                functionLikeMacros[macro.Name] = functionLikeMacro;
        }

        // Object-like macros are only expanded inside macro arguments, e.g. AV_STRINGIFY(LIBAVCODEC_VERSION).
        var objectLikeMacros = new Dictionary<string, IReadOnlyList<Token>>();
        foreach (MacroDefinition macro in macros.Where(m => !functionLikeMacros.ContainsKey(m.Name)))
        {
            try
            {
                objectLikeMacros[macro.Name] = Tokenizer.Tokenize(CleanUp(macro.SourceExpression)).ToArray();
            }
            catch (NotSupportedException)
            {
                // not tokenizable, can't be expanded either
            }
        }

        // <stdint.h> constant macros, in case the system headers didn't provide them
        foreach ((string name, string type) in new[] { ("INT32_C", "int32_t"), ("UINT32_C", "uint32_t"), ("INT64_C", "int64_t"), ("UINT64_C", "uint64_t") })
        {
            if (!functionLikeMacros.ContainsKey(name) &&
                FunctionLikeMacro.TryParse(name, $"(c) (({type})(c))", true, out FunctionLikeMacro stdintMacro))
                functionLikeMacros[name] = stdintMacro;
        }

        // Expanding everything lets more macros become const, e.g. FFERRTAG('E','O','F',' ').
        // Where the expansion isn't a C# expression (AV_VERSION pastes "1.2.3"), macros with a hand written
        // C# counterpart (e.g. AV_VERSION, AV_VERSION_INT) stay calls.
        MacroExpander fullExpander = new(functionLikeMacros.Values, objectLikeMacros, []);
        MacroExpander expander = new(functionLikeMacros.Values, objectLikeMacros, _context.WellKnownMacros.Keys);

        foreach (MacroDefinition macro in macros)
        {
            if (functionLikeMacros.ContainsKey(macro.Name))
                continue;

            string expression = CleanUp(macro.SourceExpression);

            try
            {
                _macroExpressionMap.Add(macro.Name, ClangMacroParser.Parser.Parse(fullExpander.Expand(expression)));
                continue;
            }
            catch (NotSupportedException)
            {
                // fall back to keeping the well known macros as calls
            }

            try
            {
                IReadOnlyList<Token> tokens = expander.Expand(expression);
                _macroExpressionMap.Add(macro.Name, ClangMacroParser.Parser.Parse(tokens));
            }
            catch (NotSupportedException e)
            {
                Trace.TraceError($"Cannot parse macro expression: {expression}: {e.Message}");
            }
            catch (Exception e)
            {
                Trace.TraceError($"Cannot parse macro expression: {expression}: {e.Message}");
            }
        }

        foreach (MacroDefinition macro in macros)
            Process(macro);

        var validMacros = macros.Where(m => m.IsValid).ToDictionary(m => m.Name);
        foreach (MacroDefinition macro in macros)
        {
            if (functionLikeMacros.TryGetValue(macro.Name, out FunctionLikeMacro functionLikeMacro) &&
                !_context.WellKnownMacros.ContainsKey(macro.Name) && !_context.HandWrittenMacros.Contains(macro.Name))
                ProcessFunctionLike(macro, functionLikeMacro, expander, validMacros);
        }
    }

    // A function-like macro gets one overload per parameter type that its body can be translated for.
    private static readonly MacroValueType[] OverloadParameterTypes =
        [MacroValueType.Int, MacroValueType.UInt, MacroValueType.Long, MacroValueType.ULong, MacroValueType.Double];

    private void ProcessFunctionLike(MacroDefinition macro, FunctionLikeMacro functionLikeMacro, MacroExpander expander,
        IReadOnlyDictionary<string, MacroDefinition> validMacros)
    {
        if (functionLikeMacro.IsVariadic || functionLikeMacro.Body.Count == 0)
            return;

        // A macro that ignores its parameters (e.g. AV_HAS_STD_ATTRIBUTE) is compiler feature probing, not a function.
        if (functionLikeMacro.Parameters.Count > 0 &&
            !functionLikeMacro.Body.Any(t => t.IsIdentifier() && functionLikeMacro.Parameters.Contains(t.Value)))
            return;

        IExpression body;
        try
        {
            IReadOnlyList<Token> expanded = expander.Expand(functionLikeMacro.Body);

            // Stringified or pasted parameters (AV_STRINGIFY, AV_GLUE) work on the argument's text, which a method never sees.
            if (expanded.Count(t => t.IsString()) != functionLikeMacro.Body.Count(t => t.IsString()) ||
                functionLikeMacro.Body.Any(t => t.IsOperator("#") || t.IsOperator("##")))
                return;

            body = ClangMacroParser.Parser.Parse(expanded);
        }
        catch (NotSupportedException e)
        {
            Trace.TraceError($"Cannot parse function-like macro {functionLikeMacro}: {e.Message}");
            return;
        }

        (string Code, MacroValueType Type)? ResolveVariable(string name)
        {
            if (_context.WellKnownEnumItems.TryGetValue(name, out string value))
            {
                if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)) return (value, MacroValueType.Int);
                if (long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)) return ($"{value}L", MacroValueType.Long);
                if (ulong.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out _)) return ($"{value}UL", MacroValueType.ULong);
                return null;
            }

            if (validMacros.TryGetValue(name, out MacroDefinition constant) && MacroFunctionTranslator.FromCSharp(constant.TypeName) is { } type)
                return (name, type);
            return null;
        }

        MacroValueType? ResolveCall(string name) =>
            _context.WellKnownMacros.TryGetValue(name, out TypeOrAlias type) && type.IsType ? MacroFunctionTranslator.FromCSharp(type.ToString()) : null;

        MacroValueType? ResolveCastType(string typeName)
        {
            TypeOrAlias type = GetTypeAlias(typeName);
            return type.IsType ? MacroFunctionTranslator.FromCSharp(type.ToString()) : null;
        }

        var signatures = new HashSet<string>();
        IEnumerable<MacroValueType> parameterTypes = functionLikeMacro.Parameters.Count == 0 ? [MacroValueType.Int] : OverloadParameterTypes;
        foreach (MacroValueType parameterType in parameterTypes)
        {
            var parameters = functionLikeMacro.Parameters.ToDictionary(p => p, _ => parameterType);
            try
            {
                (string code, MacroValueType returnType) =
                    new MacroFunctionTranslator(parameters, ResolveVariable, ResolveCall, ResolveCastType).Translate(body);

                var parameterList = functionLikeMacro.Parameters.Select(p => (MacroFunctionTranslator.ToCSharp(parameterType), p)).ToArray();
                if (signatures.Add(string.Join(",", parameterList.Select(p => p.Item1))))
                    macro.Overloads.Add(new MacroFunctionOverload(MacroFunctionTranslator.ToCSharp(returnType), parameterList, code));
            }
            catch (NotSupportedException e)
            {
                Trace.TraceInformation($"Function-like macro {macro.Name} has no {parameterType} overload: {e.Message}");
            }
        }

        if (macro.Overloads.Count > 0)
            macro.Content = $"{functionLikeMacro.Name}({string.Join(", ", functionLikeMacro.Parameters)}) {CleanUp(string.Join(" ", functionLikeMacro.Body.Select(t => t.Spelling)))}";
    }

    private void Process(MacroDefinition macro)
    {
        // Process runs again for every parsed library, so always start from the C source text.
        macro.Expression = CleanUp(macro.SourceExpression);
        macro.IsValid = false;
        macro.IsConst = false;
        macro.Overloads.Clear();
        macro.Dependencies.Clear();

        if (!_macroExpressionMap.TryGetValue(macro.Name, out IExpression expression) || expression == null)
            return;

        TypeOrAlias typeOrAlias = DeduceType(expression);
        if (typeOrAlias == null)
            return;

        expression = Rewrite(expression);

        macro.TypeName = typeOrAlias.ToString();
        macro.Content = $"{macro.Name} = {CleanUp(macro.SourceExpression)}";
        macro.IsValid = typeOrAlias.IsType || _context.TypeAliases.ContainsKey(typeOrAlias.Alias);
        if (!macro.IsValid)
            return; // keep the original C text in the generated comment

        macro.Expression = Serialize(expression);
        macro.IsConst = IsConst(expression);
        // C casts truncate; in a C# constant a narrowing cast that changes the value is a compile error
        if (macro.IsConst && ContainsCast(expression))
            macro.Expression = $"unchecked({macro.Expression})";
        CollectDependencies(expression, macro.Dependencies);
    }

    private static bool ContainsCast(IExpression expression) => expression switch
    {
        CastExpression => true,
        BinaryExpression e => ContainsCast(e.Left) || ContainsCast(e.Right),
        UnaryExpression e => ContainsCast(e.Operand),
        ConditionalExpression e => ContainsCast(e.Condition) || ContainsCast(e.WhenTrue) || ContainsCast(e.WhenFalse),
        CallExpression e => e.Arguments.Any(ContainsCast),
        _ => false
    };

    private void CollectDependencies(IExpression expression, HashSet<string> dependencies)
    {
        switch (expression)
        {
            case BinaryExpression e:
                CollectDependencies(e.Left, dependencies);
                CollectDependencies(e.Right, dependencies);
                break;
            case UnaryExpression e:
                CollectDependencies(e.Operand, dependencies);
                break;
            case ConditionalExpression e:
                CollectDependencies(e.Condition, dependencies);
                CollectDependencies(e.WhenTrue, dependencies);
                CollectDependencies(e.WhenFalse, dependencies);
                break;
            case CastExpression e:
                CollectDependencies(e.Operand, dependencies);
                break;
            case CallExpression e:
                foreach (IExpression argument in e.Arguments)
                    CollectDependencies(argument, dependencies);
                break;
            case VariableExpression e when _macroExpressionMap.ContainsKey(e.Name):
                _ = dependencies.Add(e.Name);
                break;
        }
    }

    private static string CleanUp(string expression)
    {
        string oneLine = EolEscapeRegex.Replace(expression, string.Empty);
        string trimmed = oneLine.Trim();
        return trimmed;
    }

    private TypeOrAlias DeduceType(IExpression expression) => expression switch
    {
        BinaryExpression e => DeduceType(e),
        UnaryExpression e => e.OperationType == OperationType.Not ? typeof(bool) : DeduceType(e.Operand),
        ConditionalExpression e => Widest(DeduceType(e.WhenTrue), DeduceType(e.WhenFalse)),
        CastExpression e => GetTypeAlias(e.TargetType),
        CallExpression e => DeduceCallType(e),
        VariableExpression e => DeduceType(e),
        ConstantExpression e => e.Value.GetType(),
        _ => throw new NotSupportedException()
    };

    private TypeOrAlias DeduceCallType(CallExpression e) => GetWellKnownMacroType(e.Name);

    private static TypeOrAlias Widest(TypeOrAlias left, TypeOrAlias right) => left.Precedence > right.Precedence ? right : left;

    private TypeOrAlias DeduceType(BinaryExpression expression)
    {
        OperationType operationType = expression.OperationType;
        if (operationType.IsConditional() || operationType.IsComparison())
            return typeof(bool);

        TypeOrAlias leftType = DeduceType(expression.Left);
        if (operationType.IsShift())
            return leftType; // the type of a shift is the type of its left operand

        TypeOrAlias rightType = DeduceType(expression.Right);
        return Widest(leftType, rightType);
    }

    private TypeOrAlias DeduceType(VariableExpression expression) =>
        _macroExpressionMap.TryGetValue(expression.Name, out IExpression nested) && nested != null
            ? DeduceType(nested)
            : GetWellKnownMacroType(expression.Name);

    private IExpression Rewrite(IExpression expression)
    {
        switch (expression)
        {
            case BinaryExpression e:
            {
                IExpression left = Rewrite(e.Left);
                IExpression right = Rewrite(e.Right);
                TypeOrAlias leftType = DeduceType(left);
                TypeOrAlias rightType = DeduceType(right);

                if (e.OperationType.IsBitwise() && leftType.Precedence != rightType.Precedence)
                {
                    TypeOrAlias toType = leftType.Precedence > rightType.Precedence ? rightType : leftType;
                    if (leftType != toType)
                        left = new CastExpression(toType.ToString(), left);
                    if (rightType != toType)
                        right = new CastExpression(toType.ToString(), right);
                }

                return new BinaryExpression(left, e.OperationType, right);
            }
            case UnaryExpression e:
                return new UnaryExpression(e.OperationType, Rewrite(e.Operand));
            case ConditionalExpression e:
                return new ConditionalExpression(Rewrite(e.Condition), Rewrite(e.WhenTrue), Rewrite(e.WhenFalse));
            case CastExpression e:
                return new CastExpression(e.TargetType, Rewrite(e.Operand));
            case CallExpression e:
                return new CallExpression(e.Name, e.Arguments.Select(Rewrite));
            case VariableExpression e:
                return Rewrite(e);
            case ConstantExpression e:
                return e;
            default:
                return expression;
        }
    }

    private IExpression Rewrite(VariableExpression expression) =>
        _context.WellKnownEnumItems.TryGetValue(expression.Name, out string fullName)
            ? new VariableExpression(fullName)
            : expression;

    private string Serialize(IExpression expression) => expression switch
    {
        BinaryExpression e =>
            $"{SerializeOperand(e.Left, e.OperationType.GetPrecedence(), false)} {e.OperationType.ToOperationTypeString()} {SerializeOperand(e.Right, e.OperationType.GetPrecedence(), true)}",
        UnaryExpression e => $"{e.OperationType.ToOperationTypeString()}{SerializeOperand(e.Operand, OperationTypeExtensions.UnaryPrecedence, true)}",
        ConditionalExpression e =>
            $"{SerializeOperand(e.Condition, OperationTypeExtensions.ConditionalPrecedence, false)} ? {Serialize(e.WhenTrue)} : {SerializeOperand(e.WhenFalse, OperationTypeExtensions.ConditionalPrecedence, true)}",
        CastExpression e => $"({GetTypeAlias(e.TargetType)})({Serialize(e.Operand)})",
        CallExpression e => $"{e.Name}({string.Join(", ", e.Arguments.Select(Serialize))})",
        VariableExpression e => e.Name,
        ConstantExpression e => Serialize(e.Value),
        _ => throw new NotSupportedException()
    };

    /// <summary>Serializes an operand, adding parentheses where C# precedence would otherwise change its meaning.</summary>
    private string SerializeOperand(IExpression operand, int parentPrecedence, bool isRightOperand)
    {
        int precedence = operand switch
        {
            BinaryExpression b => b.OperationType.GetPrecedence(),
            ConditionalExpression => OperationTypeExtensions.ConditionalPrecedence,
            UnaryExpression => OperationTypeExtensions.UnaryPrecedence,
            _ => 0
        };

        // "- -x" must not become "--x"; unary operands always get parentheses when they are compound
        bool needsParentheses = parentPrecedence == OperationTypeExtensions.UnaryPrecedence
            ? precedence > 0
            : precedence > parentPrecedence || (isRightOperand && precedence == parentPrecedence);

        string serialized = Serialize(operand);
        return needsParentheses ? $"({serialized})" : serialized;
    }

    internal TypeOrAlias GetWellKnownMacroType(string macroName) => _context.WellKnownMacros.TryGetValue(macroName, out TypeOrAlias alias)
            ? alias
            : _context.WellKnownEnumItems.TryGetValue(macroName, out _) ? new TypeOrAlias(typeof(int)) : new TypeOrAlias(macroName);

    internal TypeOrAlias GetTypeAlias(string typeName) =>
        _context.TypeAliases.TryGetValue(typeName, out TypeOrAlias alias) ? alias
        : BuiltinTypes.TryGetValue(typeName, out alias) ? alias
        : typeName;

    private string Serialize(object value)
    {
        if (value is double d)
            return string.Format(CultureInfo.InvariantCulture, "{0}D", d);
        if (value is float f)
            return string.Format(CultureInfo.InvariantCulture, "{0}F", f);
        if (value is char c)
            return $"\'{c}\'";
        if (value is string s)
            return $"\"{s}\"";
        if (value is long l)
            return string.Format(CultureInfo.InvariantCulture, "0x{0:x}L", l);
        if (value is ulong ul)
            return string.Format(CultureInfo.InvariantCulture, "0x{0:x}UL", ul);
        if (value is int i)
            return string.Format(CultureInfo.InvariantCulture, "0x{0:x}", i);
        return value is uint ui
            ? string.Format(CultureInfo.InvariantCulture, "0x{0:x}U", ui)
            : value is bool b ? b ? "true" : "false" : throw new NotSupportedException();
    }

    private bool IsConst(IExpression expression) => expression switch
    {
        BinaryExpression e => IsConst(e.Left) && IsConst(e.Right),
        UnaryExpression e => IsConst(e.Operand),
        ConditionalExpression e => IsConst(e.Condition) && IsConst(e.WhenTrue) && IsConst(e.WhenFalse),
        CastExpression e => IsConst(e.Operand),
        CallExpression _ => false,
        // enum items are inlined as their numeric value by Rewrite, so they are constants too
        VariableExpression e => _context.WellKnownEnumItems.ContainsKey(e.Name) ||
                                e.Name.Length > 0 && (char.IsDigit(e.Name[0]) || e.Name[0] == '-') ||
                                (_macroExpressionMap.TryGetValue(e.Name, out IExpression nested) && nested != null && IsConst(nested)),
        ConstantExpression _ => true,
        _ => throw new NotSupportedException()
    };
}
