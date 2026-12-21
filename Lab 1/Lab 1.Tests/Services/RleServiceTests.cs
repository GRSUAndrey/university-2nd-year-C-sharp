using System;
using GeneticSearch.Services;
using Xunit;

namespace GeneticSearch.Tests.Services
{
    public class RleServiceTests
    {
        private readonly RleService _service = new RleService();

        [Theory]
        [InlineData("3A2BC", "AAABBC")]
        [InlineData("3ABC", "AAABC")]
        [InlineData("ABC", "ABC")]
        public void Decode_ExpandsRunsAndKeepsLiteralCharacters(string encoded, string expected)
        {
            string actual = _service.Decode(encoded);

            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("", "")]
        [InlineData("AABBCCC", "AABB3C")]
        [InlineData("AAAB", "3AB")]
        public void Encode_UsesRunLengthEncodingForRunsOfThreeOrMore(string plain, string expected)
        {
            string actual = _service.Encode(plain);

            Assert.Equal(expected, actual);
        }

        [Fact]
        public void EncodeAndDecode_RoundTripRunsLongerThanNineCharacters()
        {
            string original = new string('A', 12) + new string('B', 10) + "CC";

            string encoded = _service.Encode(original);
            string decoded = _service.Decode(encoded);

            Assert.Equal(original, decoded);
            Assert.Equal("9A3A9BBCC", encoded);
        }

        [Fact]
        public void Decode_ThrowsFormatExceptionWhenCountHasNoFollowingCharacter()
        {
            Assert.Throws<FormatException>(() => _service.Decode("ABC3"));
        }

        [Fact]
        public void Decode_ThrowsFormatExceptionWhenCountIsZero()
        {
            Assert.Throws<FormatException>(() => _service.Decode("0A"));
        }
    }
}
