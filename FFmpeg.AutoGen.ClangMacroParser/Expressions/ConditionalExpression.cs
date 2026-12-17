namespace FFmpeg.AutoGen.ClangMacroParser.Expressions
{
    /// <summary>The C ternary operator: <c>condition ? whenTrue : whenFalse</c>.</summary>
    public class ConditionalExpression : IExpression
    {
        public ConditionalExpression(IExpression condition, IExpression whenTrue, IExpression whenFalse)
        {
            Condition = condition;
            WhenTrue = whenTrue;
            WhenFalse = whenFalse;
        }

        public IExpression Condition { get; }
        public IExpression WhenTrue { get; }
        public IExpression WhenFalse { get; }
    }
}
