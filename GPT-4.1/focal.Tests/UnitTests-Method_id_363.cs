using Xunit;

namespace focal.Tests
{
    public class Method_id_363Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRightAlreadyAtOrAboveNReturnsRightDirectly() { int result = Method_id_363.ComputeNewRightValue("abcde", 3, 1, 3); Assert.Equal(3, result); }
[Theory] [InlineData("abcabc", 6, 0, 2, 3)] [InlineData("aaaaaa", 6, 0, 0, 6)] [InlineData("abcddabc", 8, 3, 6, 6)] public void TestMainWhileMatchesAndStops(string concatStr, int n, int left, int right, int expected) { int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(expected, result); }
[Fact] public void TestNoMatchesReturnsOriginalRight() { int result = Method_id_363.ComputeNewRightValue("abcde", 5, 1, 2); Assert.Equal(2, result); }
[Fact] public void TestConcatStrShorterThanRightThrowsArgumentOutOfRange() { Assert.Throws<ArgumentOutOfRangeException>(() => { var x = Method_id_363.ComputeNewRightValue("ab", 5, 1, 3); }); }

    }
}
