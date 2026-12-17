using FFmpeg.AutoGen.ClangMacroParser.Tokenization;

namespace FFmpeg.AutoGen.ClangMacroParser.Test
{
    [TestClass]
    public class MacroExpanderTest
    {
        private static FunctionLikeMacro Define(string name, string definition, bool? isFunctionLike = true)
        {
            Assert.IsTrue(FunctionLikeMacro.TryParse(name, definition, isFunctionLike, out var macro), $"{name} should be function-like");
            return macro!;
        }

        private static string Expand(string expression, params FunctionLikeMacro[] macros) =>
            string.Join(" ", new MacroExpander(macros).Expand(expression).Select(t => t.Spelling));

        [TestMethod]
        public void ParsesParameterList()
        {
            var macro = Define("FFALIGN", "(x, a) (((x)+(a)-1)&~((a)-1))");
            CollectionAssert.AreEqual(new[] { "x", "a" }, macro.Parameters.ToArray());
            Assert.IsFalse(macro.IsVariadic);
            Assert.AreEqual("(", macro.Body[0].Value);
        }

        [TestMethod]
        public void ParsesVariadicAndEmptyParameterLists()
        {
            var variadic = Define("LOG", "(fmt, ...) printf(fmt, __VA_ARGS__)");
            Assert.IsTrue(variadic.IsVariadic);
            CollectionAssert.AreEqual(new[] { "fmt" }, variadic.Parameters.ToArray());

            var empty = Define("NONE", "() 42", null);
            Assert.AreEqual(0, empty.Parameters.Count);
        }

        [TestMethod]
        [DataRow("(1)")]
        [DataRow("(A) | (B)")]
        [DataRow("(AV_CH_FRONT_LEFT|AV_CH_FRONT_RIGHT)")]
        [DataRow("(-1)")]
        [DataRow("((a) + 1)")]
        [DataRow("42")]
        public void ObjectLikeDefinitionsAreNotFunctionLike(string definition) =>
            Assert.IsFalse(FunctionLikeMacro.TryParse("X", definition, null, out _));

        [TestMethod]
        [DataRow("(e) (-(e))")]
        [DataRow("(a, b) ((a) > (b) ? (a) : (b))")]
        [DataRow("(s) #s")]
        public void FunctionLikeDefinitionsAreDetectedWithoutHint(string definition) =>
            Assert.IsTrue(FunctionLikeMacro.TryParse("X", definition, null, out _));

        [TestMethod]
        public void HintOverridesHeuristic()
        {
            // #define AV_HAS_STD_ATTRIBUTE(x) 0 -- the parameter is unused, only the hint can tell
            Assert.IsFalse(FunctionLikeMacro.TryParse("X", "(x) 0", null, out _));
            Assert.IsTrue(FunctionLikeMacro.TryParse("X", "(x) 0", true, out _));
            Assert.IsFalse(FunctionLikeMacro.TryParse("X", "(e) (-(e))", false, out _));
        }

        [TestMethod]
        public void SubstitutesParameters()
        {
            var averror = Define("AVERROR", "(e) (-(e))");
            Assert.AreEqual("( - ( EINVAL ) )", Expand("AVERROR(EINVAL)", averror));
        }

        [TestMethod]
        public void SubstitutesWholeTokensOnly()
        {
            // the old string.Replace based expansion turned "a" inside "av_x" into the argument too
            var macro = Define("F", "(a) av_x + a");
            Assert.AreEqual("av_x + 1", Expand("F(1)", macro));
        }

        [TestMethod]
        public void PastesTokens()
        {
            var ne = Define("AV_PIX_FMT_NE", "(be, le) AV_PIX_FMT_##le");
            Assert.AreEqual("AV_PIX_FMT_BGRA", Expand("AV_PIX_FMT_NE(ARGB, BGRA)", ne));
            Assert.AreEqual("AV_PIX_FMT_RGB0", Expand("AV_PIX_FMT_NE(0BGR, RGB0)", ne));
            Assert.AreEqual(TokenType.Identifier, new MacroExpander(new[] { ne }).Expand("AV_PIX_FMT_NE(ARGB, BGRA)").Single().TokenType);
        }

        [TestMethod]
        public void PastesNumbers()
        {
            var macro = Define("CAT", "(a, b) a ## b");
            var token = new MacroExpander(new[] { macro }).Expand("CAT(12, 34)").Single();
            Assert.AreEqual(TokenType.Number, token.TokenType);
            Assert.AreEqual(1234, Parser.Parse(new[] { token }).As<Expressions.ConstantExpression>().Value);
        }

        [TestMethod]
        public void PasteWithEmptyArgumentKeepsOtherOperand()
        {
            var macro = Define("CAT", "(a, b) a ## b");
            Assert.AreEqual("x", Expand("CAT(x,)", macro));
            Assert.AreEqual("y", Expand("CAT(,y)", macro));
        }

        [TestMethod]
        public void Stringifies()
        {
            var macro = Define("AV_TOSTRING", "(s) #s");
            var token = new MacroExpander(new[] { macro }).Expand("AV_TOSTRING(a  +   b)").Single();
            Assert.AreEqual(TokenType.String, token.TokenType);
            Assert.AreEqual("a + b", token.Value);
        }

        [TestMethod]
        public void StringifyDoesNotExpandArgument()
        {
            var toString = Define("AV_TOSTRING", "(s) #s");
            var stringify = Define("AV_STRINGIFY", "(s) AV_TOSTRING(s)");
            var ver = Define("V", "() 5");
            // AV_STRINGIFY expands its argument first, AV_TOSTRING does not
            Assert.AreEqual("\"V()\"", Expand("AV_TOSTRING(V())", toString, stringify, ver));
            Assert.AreEqual("\"5\"", Expand("AV_STRINGIFY(V())", toString, stringify, ver));
        }

        [TestMethod]
        public void ExpandsNestedCallsAndArguments()
        {
            var max = Define("FFMAX", "(a, b) ((a) > (b) ? (a) : (b))");
            var max3 = Define("FFMAX3", "(a, b, c) FFMAX(FFMAX(a,b),c)");
            var expression = Parser.Parse(new MacroExpander(new[] { max, max3 }).Expand("FFMAX3(1, 2, 3)").ToArray());
            Assert.IsInstanceOfType(expression, typeof(Expressions.ConditionalExpression));
        }

        [TestMethod]
        public void ArgumentsMayContainCommasInParentheses()
        {
            var first = Define("FIRST", "(a, b) a");
            Assert.AreEqual("F ( 1 , 2 )", Expand("FIRST(F(1, 2), 3)", first));
        }

        [TestMethod]
        public void VariadicArguments()
        {
            var macro = Define("CALL", "(f, ...) f(__VA_ARGS__)");
            Assert.AreEqual("g ( 1 , 2 , 3 )", Expand("CALL(g, 1, 2, 3)", macro));
        }

        [TestMethod]
        public void RecursiveMacroIsNotExpandedAgain()
        {
            var macro = Define("foo", "(x) foo(x + 1)");
            Assert.AreEqual("foo ( 1 + 1 )", Expand("foo(1)", macro));
        }

        [TestMethod]
        public void NameWithoutCallIsNotExpanded()
        {
            var macro = Define("F", "(x) x");
            Assert.AreEqual("F + 1", Expand("F + 1", macro));
        }

        [TestMethod]
        public void WrongArgumentCountIsRejected()
        {
            var macro = Define("F", "(a, b) a + b");
            Assert.ThrowsExactly<NotSupportedException>(() => Expand("F(1)", macro));
        }

        [TestMethod]
        public void ArgumentsExpandObjectLikeMacrosAndKeptCalls()
        {
            // libavcodec/version.h: #define LIBAVCODEC_IDENT "Lavc" AV_STRINGIFY(LIBAVCODEC_VERSION)
            var macros = new[]
            {
                Define("AV_TOSTRING", "(s) #s"),
                Define("AV_STRINGIFY", "(s) AV_TOSTRING(s)"),
                Define("AV_VERSION_DOT", "(a, b, c) a ##.## b ##.## c"),
                Define("AV_VERSION", "(a, b, c) AV_VERSION_DOT(a, b, c)"),
            };
            var objectLike = new Dictionary<string, IReadOnlyList<Token>>
            {
                ["LIBAVCODEC_VERSION"] = Tokenizer.Tokenize("AV_VERSION(LIBAVCODEC_VERSION_MAJOR, LIBAVCODEC_VERSION_MINOR, LIBAVCODEC_VERSION_MICRO)").ToArray(),
                ["LIBAVCODEC_VERSION_MAJOR"] = Tokenizer.Tokenize("62").ToArray(),
                ["LIBAVCODEC_VERSION_MINOR"] = Tokenizer.Tokenize("3").ToArray(),
                ["LIBAVCODEC_VERSION_MICRO"] = Tokenizer.Tokenize("100").ToArray(),
            };
            var expander = new MacroExpander(macros, objectLike, new[] { "AV_VERSION" });

            var ident = Parser.Parse(expander.Expand("\"Lavc\" AV_STRINGIFY(LIBAVCODEC_VERSION)").ToArray());
            Assert.AreEqual("Lavc62.3.100", ident.As<Expressions.ConstantExpression>().Value);

            // at the top level kept calls and object-like macros stay as they are
            Assert.AreEqual("AV_VERSION ( LIBAVCODEC_VERSION_MAJOR , 3 , 100 )",
                string.Join(" ", expander.Expand("AV_VERSION(LIBAVCODEC_VERSION_MAJOR, 3, 100)").Select(t => t.Spelling)));
        }

        [TestMethod]
        public void VersionMacros()
        {
            var versionInt = Define("AV_VERSION_INT", "(a, b, c) ((a)<<16 | (b)<<8 | (c))");
            var major = Define("AV_VERSION_MAJOR", "(a) ((a) >> 16)");
            var tokens = new MacroExpander(new[] { versionInt, major }).Expand("AV_VERSION_MAJOR(AV_VERSION_INT(60, 3, 100))");
            Assert.IsNotNull(Parser.Parse(tokens.ToArray()));
        }
    }

    internal static class ExpressionTestExtensions
    {
        public static T As<T>(this Expressions.IExpression expression) where T : Expressions.IExpression => (T)expression;
    }
}
