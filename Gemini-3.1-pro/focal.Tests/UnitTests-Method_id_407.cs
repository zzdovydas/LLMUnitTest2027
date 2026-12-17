using Xunit;

namespace focal.Tests
{
    public class Method_id_407Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() { string input = ""; int result = Method_id_407.CountGaps(input); Assert.Equal(0, result); }
[Fact] public void TestStringWithoutGapsReturnsZero() { string input = "hello"; int result = Method_id_407.CountGaps(input); Assert.Equal(0, result); }
[Fact] public void TestStringWithSingleGapReturnsOne() { string input = "a-b"; int result = Method_id_407.CountGaps(input); Assert.Equal(1, result); }
[Fact] public void TestStringWithMultipleIsolatedGapsReturnsCorrectCount() { string input = "a-b-c"; int result = Method_id_407.CountGaps(input); Assert.Equal(2, result); }
[Fact] public void TestStringWithConsecutiveGapsReturnsCorrectCount() { string input = "a--b---c"; int result = Method_id_407.CountGaps(input); Assert.Equal(2, result); }
[Fact] public void TestStringStartingAndEndingWithGapsReturnsCorrectCount() { string input = "-a-"; int result = Method_id_407.CountGaps(input); Assert.Equal(2, result); }
[Fact] public void TestStringWithOnlyGapsReturnsOne() { string input = "---"; int result = Method_id_407.CountGaps(input); Assert.Equal(1, result); }

    }
}
