using Xunit;

namespace focal.Tests
{
    public class Method_id_363Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRightGreaterOrEqualNReturnsInitialRight() { string concatStr = "abc"; int n = 3; int left = 0; int right = 3; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(3, result); }
[Fact] public void TestNoMatchOnFirstIterationReturnsInitialRight() { string concatStr = "abc"; int n = 3; int left = 0; int right = 1; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(1, result); }
[Fact] public void TestMatchUntilRightEqualsNReturnsN() { string concatStr = "aaaa"; int n = 4; int left = 0; int right = 0; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(4, result); }
[Fact] public void TestMatchStopsBeforeEndReturnsCorrectRight() { string concatStr = "abac"; int n = 4; int left = 2; int right = 2; int result = Method_id_363.ComputeNewRightValue(concatStr, n, left, right); Assert.Equal(3, result); }

    }
}
