using Xunit;

namespace focal.Tests
{
    public class Method_id_407Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() { var result = Method_id_407.CountGaps(""); Assert.Equal(0, result); }
[Fact] public void TestStringWithNoGapsReturnsZero() { var result = Method_id_407.CountGaps("abcdef12345"); Assert.Equal(0, result); }
[Fact] public void TestStringWithSingleGapReturnsOne() { var result = Method_id_407.CountGaps("abc-def"); Assert.Equal(1, result); }
[Fact] public void TestStringWithMultipleNonConsecutiveGapsReturnsCorrectCount() { var result = Method_id_407.CountGaps("a-b-c-d-e"); Assert.Equal(4, result); }
[Fact] public void TestStringWithConsecutiveGapsReturnsOneForThatSequence() { var result = Method_id_407.CountGaps("a--b--c"); Assert.Equal(2, result); }
[Fact] public void TestStringStartsWithGaps() { var result = Method_id_407.CountGaps("--abc"); Assert.Equal(1, result); }
[Fact] public void TestStringEndsWithGaps() { var result = Method_id_407.CountGaps("abc--"); Assert.Equal(1, result); }
[Fact] public void TestStringAllGapsReturnsOne() { var result = Method_id_407.CountGaps("----"); Assert.Equal(1, result); }
[Fact] public void TestStringAlternatingGapsReturnsLengthDividedByTwoRoundedUp() { var result = Method_id_407.CountGaps("-a-b-c-"); Assert.Equal(4, result); }

    }
}
