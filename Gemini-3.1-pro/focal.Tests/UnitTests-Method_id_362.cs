using Xunit;

namespace focal.Tests
{
    public class Method_id_362Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MatchForZeroOrMoreDpPreviousIsTrueSetsCurrentToTrue() { string inputString = "a"; string pattern = "a*"; bool[,] dp = new bool[2, 3]; dp[1, 0] = true; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 1, 2); Assert.True(dp[1, 2]); }
[Fact] public void MatchForZeroOrMoreInputMatchesPatternSetsToPreviousI() { string inputString = "a"; string pattern = "a*"; bool[,] dp = new bool[2, 3]; dp[1, 0] = false; dp[0, 2] = true; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 1, 2); Assert.True(dp[1, 2]); }
[Fact] public void MatchForZeroOrMorePatternIsDotSetsToPreviousI() { string inputString = "a"; string pattern = ".*"; bool[,] dp = new bool[2, 3]; dp[1, 0] = false; dp[0, 2] = true; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 1, 2); Assert.True(dp[1, 2]); }
[Fact] public void MatchForZeroOrMoreNoMatchLeavesFalse() { string inputString = "a"; string pattern = "b*"; bool[,] dp = new bool[2, 3]; dp[1, 0] = false; dp[0, 2] = true; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, 1, 2); Assert.False(dp[1, 2]); }

    }
}
