using Xunit;

namespace focal.Tests
{
    public class Method_id_363Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRightEqualsNReturnsRightImmediately() { string concatStr = "abc"; int result = Method_id_363.ComputeNewRightValue(concatStr, 3, 0, 3); Assert.Equal(3, result); }
[Fact] public void TestRightGreaterThanNReturnsRight() { string concatStr = "abc"; int result = Method_id_363.ComputeNewRightValue(concatStr, 2, 0, 5); Assert.Equal(5, result); }
[Fact] public void TestFirstCharacterMismatchReturnsOriginalRight() { string concatStr = "abc"; int result = Method_id_363.ComputeNewRightValue(concatStr, 3, 1, 1); Assert.Equal(1, result); }
[Fact] public void TestAllCharactersMatchReturnsN() { string concatStr = "aaaa"; int result = Method_id_363.ComputeNewRightValue(concatStr, 4, 1, 1); Assert.Equal(4, result); }
[Fact] public void TestPartialMatchStopsAtMismatch() { string concatStr = "ababc"; int result = Method_id_363.ComputeNewRightValue(concatStr, 5, 2, 2); Assert.Equal(4, result); }

    }
}
