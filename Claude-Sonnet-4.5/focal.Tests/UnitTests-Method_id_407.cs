using Xunit;

namespace focal.Tests
{
    public class Method_id_407Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsZero() { string input = ""; int result = Method_id_407.CountGaps(input); Assert.Equal(0, result); }
[Fact] internal void TestNullStringThrowsException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_407.CountGaps(input)); }
[Fact] internal void TestSingleGapReturnsOne() { string input = "-"; int result = Method_id_407.CountGaps(input); Assert.Equal(1, result); }
[Fact] internal void TestMultipleConsecutiveGapsReturnsOne() { string input = "---"; int result = Method_id_407.CountGaps(input); Assert.Equal(1, result); }
[Fact] internal void TestTwoSeparateGapsReturnsTwo() { string input = "-a-"; int result = Method_id_407.CountGaps(input); Assert.Equal(2, result); }
[Fact] internal void TestMultipleSeparateGapsReturnsCorrectCount() { string input = "-a--b---c"; int result = Method_id_407.CountGaps(input); Assert.Equal(3, result); }
[Fact] internal void TestNoGapsReturnsZero() { string input = "abc"; int result = Method_id_407.CountGaps(input); Assert.Equal(0, result); }
[Fact] internal void TestGapAtStartReturnsOne() { string input = "--abc"; int result = Method_id_407.CountGaps(input); Assert.Equal(1, result); }
[Fact] internal void TestGapAtEndReturnsOne() { string input = "abc--"; int result = Method_id_407.CountGaps(input); Assert.Equal(1, result); }
[Fact] internal void TestGapAtStartAndEndReturnsTwo() { string input = "--abc--"; int result = Method_id_407.CountGaps(input); Assert.Equal(2, result); }
[Fact] internal void TestAlternatingGapsAndCharacters() { string input = "-a-b-c-"; int result = Method_id_407.CountGaps(input); Assert.Equal(4, result); }
[Fact] internal void TestSingleCharacterReturnsZero() { string input = "a"; int result = Method_id_407.CountGaps(input); Assert.Equal(0, result); }
[Fact] internal void TestComplexPattern() { string input = "a--b-c---d"; int result = Method_id_407.CountGaps(input); Assert.Equal(3, result); }

    }
}
