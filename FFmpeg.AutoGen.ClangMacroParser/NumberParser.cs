using System;
using System.Globalization;
using System.Linq;

namespace FFmpeg.AutoGen.ClangMacroParser
{
    public static class NumberParser
    {
        public static object Parse(string value)
        {
            var isHex = value.StartsWith("0x", StringComparison.OrdinalIgnoreCase);

            if (isHex) return ParseInteger(value.Substring(2), 16);

            var body = value.TrimEnd('u', 'U', 'l', 'L', 'f', 'F', 'd', 'D');
            var suffix = value.Substring(body.Length);

            var isFloat = body.Contains('.') || body.IndexOfAny(new[] { 'e', 'E' }) >= 0 ||
                          suffix.IndexOfAny(new[] { 'f', 'F', 'd', 'D' }) >= 0;

            if (isFloat) return ParseDecimal(body, suffix);

            var isOctal = body.Length > 1 && body[0] == '0';
            return ParseInteger(value, isOctal ? 8 : 10);
        }

        private static object ParseDecimal(string body, string suffix)
        {
            if (suffix.IndexOfAny(new[] { 'f', 'F' }) >= 0)
                return float.TryParse(body, NumberStyles.Float, CultureInfo.InvariantCulture, out var f) ? f : throw new NotSupportedException($"Invalid number: {body}{suffix}");
            return double.TryParse(body, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) ? d : throw new NotSupportedException($"Invalid number: {body}{suffix}");
        }

        private static object ParseInteger(string value, int radix)
        {
            var digits = value.TrimEnd('u', 'U', 'l', 'L');
            var suffix = value.Substring(digits.Length).ToLowerInvariant();
            if (digits.Length == 0) throw new NotSupportedException($"Invalid number: {value}");

            ulong number;
            try
            {
                number = digits.Aggregate(0UL, (acc, c) => checked(acc * (ulong)radix + (ulong)Digit(c, radix)));
            }
            catch (OverflowException)
            {
                throw new NotSupportedException($"Number is out of range: {value}");
            }

            var isUnsigned = suffix.Contains('u');
            var isLong = suffix.Contains('l');

            // int -> uint -> long -> ulong, starting at the type the suffix asks for
            if (!isUnsigned && !isLong && number <= int.MaxValue) return (int)number;
            if (!isLong && number <= uint.MaxValue) return (uint)number;
            if (!isUnsigned && number <= long.MaxValue) return (long)number;
            return number;
        }

        private static int Digit(char c, int radix)
        {
            var digit = c >= '0' && c <= '9' ? c - '0'
                : c >= 'a' && c <= 'f' ? c - 'a' + 10
                : c >= 'A' && c <= 'F' ? c - 'A' + 10
                : int.MaxValue;
            if (digit >= radix) throw new NotSupportedException($"Invalid digit '{c}' for base {radix}.");
            return digit;
        }
    }
}
