using FindIFBot.Helpers;

namespace FindIFBot.UnitTests.Helpers
{
    public class RequestIdFormatterTests
    {
        [Theory]
        [InlineData(1, "1")]
        [InlineData(12, "12")]
        [InlineData(123, "123")]
        [InlineData(1234, "12-34")]
        [InlineData(12345, "12-345")]
        [InlineData(123456, "123-456")]
        [InlineData(1234567, "1234567")]
        public void Format_AppliesDigitGroupingRules(int requestId, string expected) =>
            RequestIdFormatter.Format(requestId).Should().Be(expected);
    }
}
