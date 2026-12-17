using Xunit;

namespace focal.Tests
{
    public class Method_id_362Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMatchForZeroOrMoreWhenDpAtIJMinus2IsTrueThenDpAtIJIsTrue() { string inputString = "abc"; string pattern = "a*"; bool[,] dp = new bool[4, 3]; dp[1, 0] = true; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 1, 2); Assert.True(dp[1, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenCharacterMatchesAndDpAtIMinus1JIsTrueThenDpAtIJIsTrue() { string inputString = "aaa"; string pattern = "a*"; bool[,] dp = new bool[4, 3]; dp[0, 2] = true; dp[2, 2] = true; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 3, 2); Assert.True(dp[3, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenCharacterMatchesAndDpAtIMinus1JIsFalseThenDpAtIJIsFalse() { string inputString = "aaa"; string pattern = "a*"; bool[,] dp = new bool[4, 3]; dp[0, 2] = false; dp[2, 2] = false; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 3, 2); Assert.False(dp[3, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenDotMatchesAndDpAtIMinus1JIsTrueThenDpAtIJIsTrue() { string inputString = "abc"; string pattern = ".*"; bool[,] dp = new bool[4, 3]; dp[0, 2] = true; dp[2, 2] = true; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 3, 2); Assert.True(dp[3, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenDotMatchesAndDpAtIMinus1JIsFalseThenDpAtIJIsFalse() { string inputString = "abc"; string pattern = ".*"; bool[,] dp = new bool[4, 3]; dp[0, 2] = false; dp[2, 2] = false; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 3, 2); Assert.False(dp[3, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenCharacterDoesNotMatchAndDpAtIJMinus2IsFalseThenDpAtIJIsFalse() { string inputString = "abc"; string pattern = "b*"; bool[,] dp = new bool[4, 3]; dp[1, 0] = false; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 1, 2); Assert.False(dp[1, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenDpAtIJMinus2IsTrueOverridesOtherConditions() { string inputString = "xyz"; string pattern = "a*"; bool[,] dp = new bool[4, 3]; dp[2, 0] = true; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 2, 2); Assert.True(dp[2, 2]); }
[Fact] public void TestMatchForZeroOrMoreWhenAllConditionsAreFalseThenDpAtIJRemainsFalse() { string inputString = "abc"; string pattern = "x*"; bool[,] dp = new bool[4, 3]; dp[1, 0] = false; dp[0, 2] = false; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 1, 2); Assert.False(dp[1, 2]); }

    }
}
