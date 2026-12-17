namespace FFmpeg.AutoGen.ClangMacroParser.Expressions
{
    public enum OperationType
    {
        Add,
        Divide,
        Modulo,
        Multiply,
        Subtract,
        And,
        Or,
        ExclusiveOr,
        LeftShift,
        RightShift,
        AndAlso,
        OrElse,
        Equal,
        NotEqual,
        GreaterThanOrEqual,
        GreaterThan,
        LessThan,
        LessThanOrEqual,
        TokenConcat,

        /// <summary>Unary logical negation, <c>!</c>.</summary>
        Not,

        /// <summary>Unary bitwise complement, <c>~</c>.</summary>
        Complement
    }
}
