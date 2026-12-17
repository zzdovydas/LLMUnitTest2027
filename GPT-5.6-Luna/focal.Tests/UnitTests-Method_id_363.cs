using Xunit;

namespace focal.Tests
{
    public class Method_id_363Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestMatchingCharactersAdvanceToN() { var concatStr = "aaaa"; var n = 4; var left = 0; var right = 1; var result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(4, result); }
[Fact] void TestMismatchStopsAtFirstNonMatchingCharacter() { var concatStr = "abca"; var n = 4; var left = 0; var right = 1; var result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(1, result); }
[Fact] void TestRightAtNReturnsRightWithoutReadingString() { var concatStr = ""; var n = 0; var left = 0; var right = 0; var result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(0, result); }
[Fact] void TestMatchingCharactersStopWhenRightReachesN() { var concatStr = "aa"; var n = 1; var left = 0; var right = 0; var result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(1, result); }
[Fact] void TestNullConcatStringThrowsWhenLoopBodyIsEvaluated() { var concatStr = (string)null; var n = 1; var left = 0; var right = 0; Assert.Throws<NullReferenceException>(() => Method_id_363.ComputeNewRightValue(concatStr, n, left, right)); }
[Fact] void TestNullConcatStringDoesNotThrowWhenRightIsNotLessThanN() { var concatStr = (string)null; var n = 0; var left = 0; var right = 0; var result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(0, result); }
[Fact] void TestNegativeRightReturnsRightWhenConditionIsFalse() { var concatStr = "abc"; var n = 0; var left = 0; var right = -1; var result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(-1, result); }

    }
}
