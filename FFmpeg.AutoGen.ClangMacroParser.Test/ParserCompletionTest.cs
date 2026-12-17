using FFmpeg.AutoGen.ClangMacroParser.Expressions;
using FFmpeg.AutoGen.ClangMacroParser.Tokenization;

namespace FFmpeg.AutoGen.ClangMacroParser.Test
{
    [TestClass]
    public class ParserCompletionTest
    {
        /// <summary>Prints an expression fully parenthesized, to make the tree shape easy to assert.</summary>
        private static string Show(IExpression e) => e switch
        {
            BinaryExpression b => $"({Show(b.Left)} {b.OperationType.ToOperationTypeString()} {Show(b.Right)})",
            UnaryExpression u => $"({u.OperationType.ToOperationTypeString()}{Show(u.Operand)})",
            CastExpression c => $"(({c.TargetType}){Show(c.Operand)})",
            ConditionalExpression c => $"({Show(c.Condition)} ? {Show(c.WhenTrue)} : {Show(c.WhenFalse)})",
            CallExpression c => $"{c.Name}({string.Join(", ", c.Arguments.Select(Show))})",
            VariableExpression v => v.Name,
            ConstantExpression { Value: char ch } => $"'{ch}'",
            ConstantExpression { Value: string s } => $"\"{s}\"",
            ConstantExpression k => $"{k.Value}",
            _ => throw new NotSupportedException()
        };

        private static string ParseAndShow(string expression) => Show(Parser.Parse(expression));

        [TestMethod]
        [DataRow("-1 + 2", "((-1) + 2)")]
        [DataRow("-(1 + 2)", "(-(1 + 2))")]
        [DataRow("~0 & 1", "((~0) & 1)")]
        [DataRow("!A || B", "((!A) || B)")]
        [DataRow("- -1", "(-(-1))")]
        [DataRow("+1", "(+1)")]
        public void Unary(string expression, string expected) => Assert.AreEqual(expected, ParseAndShow(expression));

        [TestMethod]
        [DataRow("1 + 2 * 3", "(1 + (2 * 3))")]
        [DataRow("1 - 2 - 3", "((1 - 2) - 3)")]
        [DataRow("8 / 4 % 3", "((8 / 4) % 3)")]
        [DataRow("1 << 2 + 3", "(1 << (2 + 3))")]
        [DataRow("A & B == C", "(A & (B == C))")]
        [DataRow("A | B ^ C & D", "(A | (B ^ (C & D)))")]
        [DataRow("A & B && C | D", "((A & B) && (C | D))")]
        [DataRow("A || B && C", "(A || (B && C))")]
        [DataRow("A < B == C > D", "((A < B) == (C > D))")]
        [DataRow("a>-1", "(a > (-1))")]
        public void BinaryPrecedence(string expression, string expected) => Assert.AreEqual(expected, ParseAndShow(expression));

        [TestMethod]
        [DataRow("A ? 1 : 2", "(A ? 1 : 2)")]
        [DataRow("A ? B ? 1 : 2 : 3", "(A ? (B ? 1 : 2) : 3)")]
        [DataRow("A ? 1 : B ? 2 : 3", "(A ? 1 : (B ? 2 : 3))")]
        [DataRow("A || B ? 1 + 2 : 3", "((A || B) ? (1 + 2) : 3)")]
        [DataRow("((a) >= 0 ? (a) : (-(a)))", "((a >= 0) ? a : (-a))")]
        public void Conditional(string expression, string expected) => Assert.AreEqual(expected, ParseAndShow(expression));

        [TestMethod]
        [DataRow("(unsigned int)1", "((unsigned int)1)")]
        [DataRow("(const char *)NAME", "((const char*)NAME)")]
        [DataRow("(uint64_t)-1", "((uint64_t)(-1))")]
        [DataRow("(int64_t)(A) << 32", "(((int64_t)A) << 32)")]
        [DataRow("(AVRational)X", "((AVRational)X)")]
        [DataRow("(a) - 1", "(a - 1)")]
        [DataRow("(a) >= 0", "(a >= 0)")]
        [DataRow("(category) == 41", "(category == 41)")]
        [DataRow("-(unsigned)(a)", "(-((unsigned)a))")]
        public void Cast(string expression, string expected) => Assert.AreEqual(expected, ParseAndShow(expression));

        [TestMethod]
        [DataRow("sizeof(int)", "sizeof(int)")]
        [DataRow("sizeof(AVFrame)", "sizeof(AVFrame)")]
        [DataRow("sizeof(a) / sizeof((a)[0])")]
        public void SizeOf(string expression, string? expected = null)
        {
            if (expected == null)
                Assert.ThrowsExactly<NotSupportedException>(() => Parser.Parse(expression)); // indexing is not supported
            else
                Assert.AreEqual(expected, ParseAndShow(expression));
        }

        [TestMethod]
        public void CallWithNestedArguments()
        {
            Assert.AreEqual("F(G(1, 2), (3 + 4), H())", ParseAndShow("F(G(1, 2), 3 + 4, H())"));
        }

        [TestMethod]
        [DataRow("010", 8)]
        [DataRow("0", 0)]
        [DataRow("1e3", 1000d)]
        [DataRow("1.5e-1", 0.15d)]
        [DataRow("2.5E+1f", 25f)]
        [DataRow("1LL", 1L)]
        [DataRow("1LU", 1UL)]
        [DataRow("0xFFFFFFFFU", 0xFFFFFFFFU)]
        [DataRow("0x8000000000000000L", 0x8000000000000000UL)]
        public void Numbers(string expression, object expected)
        {
            var value = ((ConstantExpression)Parser.Parse(expression)).Value;
            Assert.AreEqual(expected.GetType(), value.GetType());
            Assert.AreEqual(expected, value);
        }

        [TestMethod]
        public void Literals()
        {
            Assert.AreEqual('\n', ((ConstantExpression)Parser.Parse(@"'\n'")).Value);
            Assert.AreEqual('\0', ((ConstantExpression)Parser.Parse(@"'\0'")).Value);
            Assert.AreEqual('A', ((ConstantExpression)Parser.Parse(@"'\x41'")).Value);
            Assert.AreEqual("a\"b", ((ConstantExpression)Parser.Parse(@"""a\""b""")).Value);
            Assert.AreEqual("ab", ((ConstantExpression)Parser.Parse("\"a\" \"b\"")).Value);
        }

        [TestMethod]
        public void Comments()
        {
            Assert.AreEqual("(1 | 2)", ParseAndShow("1 /* one */ | 2 // two"));
        }

        [TestMethod]
        [DataRow("(AVRational){1, AV_TIME_BASE}")]
        [DataRow("__attribute__((deprecated)) inline")]
        [DataRow("a, b")]
        [DataRow("(a")]
        [DataRow("a = 1")]
        [DataRow("x[0]")]
        [DataRow("63.1.101")]
        [DataRow("")]
        public void Unsupported(string expression) =>
            Assert.ThrowsExactly<NotSupportedException>(() => Parser.Parse(expression));

        [TestMethod]
        public void TrailingTokensAreRejected()
        {
            // used to silently parse as "a"
            Assert.ThrowsExactly<NotSupportedException>(() => Parser.Parse("(a, b) (((a) + (b) - 1) / (b))"));
        }

        [TestMethod]
        public void OperatorsUseMaximalMunch()
        {
            var tokens = Tokenizer.Tokenize("a>-1<<=b...").Select(t => t.Value).ToArray();
            CollectionAssert.AreEqual(new[] { "a", ">", "-", "1", "<<=", "b", "..." }, tokens);
        }
    }
}
