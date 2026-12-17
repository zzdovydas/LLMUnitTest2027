using Xunit;

namespace focal.Tests
{
    public class Method_id_407Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyStringReturnsZero() { var input = ""; var result = Method_id_407.CountGaps(input); Assert.Equal(0, result); }
[Fact] void TestStringWithoutGapsReturnsZero() { var input = "abc"; var result = Method_id_407.CountGaps(input); Assert.Equal(0, result); }
[Fact] void TestSingleGapReturnsOne() { var input = "a-b"; var result = Method_id_407.CountGaps(input); Assert.Equal(1, result); }
[Fact] void TestConsecutiveHyphensCountAsOneGap() { var input = "---"; var result = Method_id_407.CountGaps(input); Assert.Equal(1, result); }
[Fact] void TestSeparatedGapsAreCountedIndividually() { var input = "a-b--c-d"; var result = Method_id_407.CountGaps(input); Assert.Equal(3, result); }
[Fact] void TestLeadingAndTrailingGapsAreCounted() { var input = "-a-"; var result = Method_id_407.CountGaps(input); Assert.Equal(2, result); }
[Fact] void TestNullStringThrowsNullReferenceException() { var input = (string)null; var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_407.CountGaps(input)); Assert.NotNull(exception); }

    }
}
