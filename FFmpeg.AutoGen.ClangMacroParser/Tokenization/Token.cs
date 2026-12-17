using System.Diagnostics;

namespace FFmpeg.AutoGen.ClangMacroParser.Tokenization
{
    [DebuggerDisplay("{" + nameof(Value) + "}, {" + nameof(TokenType) + "}")]
    public readonly struct Token
    {
        public Token(TokenType tokenType, string value, int startPosition, int length)
            : this(tokenType, value, startPosition, length, null)
        {
        }

        public Token(TokenType tokenType, string value, int startPosition, int length, string? spelling)
        {
            TokenType = tokenType;
            Value = value;
            Length = length;
            StartPosition = startPosition;
            Spelling = spelling ?? value;
        }

        public TokenType TokenType { get; }

        /// <summary>
        /// The value of the token. For char and string literals this is the decoded content
        /// (without quotes, escape sequences resolved); for every other token it equals <see cref="Spelling"/>.
        /// </summary>
        public string Value { get; }

        /// <summary>The token exactly as written in the source, e.g. <c>'\n'</c> including quotes.</summary>
        public string Spelling { get; }

        public int StartPosition { get; }
        public int Length { get; }

        public int EndPosition => StartPosition + Length;
    }
}
