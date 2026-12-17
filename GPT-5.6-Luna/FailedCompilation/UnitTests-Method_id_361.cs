using Xunit;

namespace focal.Tests
{
    public class Method_id_361Tests
    {
        // Generated tests will be inserted below.
        class MethodId361Tests { [Fact] void TestZeroOrMoreBranchSetsResultTrue() { var dp = new bool[2, 4]; dp[1, 0] = true; Method_id_361.MatchForZeroOrMore("a", "b*", dp, 1, 2); Assert.True(dp[1, 2]); } }
class MethodId361Tests { [Fact] void TestExactCharacterMatchCopiesPreviousResult() { var dp = new bool[2, 4]; dp[0, 2] = true; Method_id_361.MatchForZeroOrMore("a", "a*", dp, 1, 2); Assert.True(dp[1, 2]); } }
class MethodId361Tests { [Fact] void TestWildcardMatchCopiesPreviousResult() { var dp = new bool[2, 4]; dp[0, 2] = true; Method_id_361.MatchForZeroOrMore("a", ".*", dp, 1, 2); Assert.True(dp[1, 2]); } }
class MethodId361Tests { [Fact] void TestMismatchedCharacterLeavesResultFalse() { var dp = new bool[2, 4]; Method_id_361.MatchForZeroOrMore("a", "b*", dp, 1, 2); Assert.False(dp[1, 2]); } }

    }
}
