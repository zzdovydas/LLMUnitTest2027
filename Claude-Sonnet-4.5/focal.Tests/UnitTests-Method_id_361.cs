using Xunit;

namespace focal.Tests
{
    public class Method_id_361Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchForZeroOrMoreWhenDpIJMinus2IsTrueSetsDpIJToTrue() { string inputString = "abc"; string pattern = "a*c"; bool[,] dp = new bool[4, 4]; dp[1, 0] = true; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, 1, 2); Assert.True(dp[1, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenCharacterMatchesPatternAndDpIMinus1JIsTrueSetsDpIJToTrue() { string inputString = "aaa"; string pattern = "a*"; bool[,] dp = new bool[4, 3]; dp[1, 2] = true; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, 2, 2); Assert.True(dp[2, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenCharacterMatchesPatternAndDpIMinus1JIsFalseSetsDpIJToFalse() { string inputString = "aaa"; string pattern = "a*"; bool[,] dp = new bool[4, 3]; dp[1, 2] = false; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, 2, 2); Assert.False(dp[2, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenPatternHasDotAndDpIMinus1JIsTrueSetsDpIJToTrue() { string inputString = "abc"; string pattern = ".*"; bool[,] dp = new bool[4, 3]; dp[1, 2] = true; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, 2, 2); Assert.True(dp[2, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenPatternHasDotAndDpIMinus1JIsFalseSetsDpIJToFalse() { string inputString = "abc"; string pattern = ".*"; bool[,] dp = new bool[4, 3]; dp[1, 2] = false; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, 2, 2); Assert.False(dp[2, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenCharacterDoesNotMatchPatternAndDpIJMinus2IsFalseLeavesDefaultFalse() { string inputString = "abc"; string pattern = "d*c"; bool[,] dp = new bool[4, 4]; dp[1, 0] = false; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, 1, 2); Assert.False(dp[1, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenDpIJMinus2IsTrueAndCharacterMatchesSetsDpIJToTrue() { string inputString = "aaa"; string pattern = "a*"; bool[,] dp = new bool[4, 3]; dp[2, 0] = true; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, 2, 2); Assert.True(dp[2, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenDpIJMinus2IsFalseAndCharacterMatchesAndDpIMinus1JIsTrueSetsDpIJToTrue() { string inputString = "aaa"; string pattern = "a*"; bool[,] dp = new bool[4, 3]; dp[2, 0] = false; dp[1, 2] = true; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, 2, 2); Assert.True(dp[2, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenAllConditionsAreFalseLeavesDefaultFalse() { string inputString = "abc"; string pattern = "d*"; bool[,] dp = new bool[4, 3]; dp[1, 0] = false; dp[0, 2] = false; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, 1, 2); Assert.False(dp[1, 2]); }

    }
}
