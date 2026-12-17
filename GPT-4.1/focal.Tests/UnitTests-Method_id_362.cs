using Xunit;

namespace focal.Tests
{
    public class Method_id_362Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MatchForZeroOrMoreDpPreviousTrueSetsDpToTrue() { var inputString = "abc"; var pattern = "ab*c"; var dp = new bool[4,5]; dp[2,2] = true; int i = 2; int j = 4; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, i, j); Assert.True(dp[i,j]); }
[Fact] public void MatchForZeroOrMorePatternCharMatchSetsDpToPreviousDp() { var inputString = "aaaa"; var pattern = "a*"; var dp = new bool[5,3]; dp[3,2] = true; int i = 4; int j = 2; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, i, j); Assert.True(dp[i, j]); }
[Fact] public void MatchForZeroOrMorePatternDotSetsDpToPreviousDp() { var inputString = "ab"; var pattern = ".*"; var dp = new bool[3,3]; dp[1,2] = true; int i = 2; int j = 2; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, i, j); Assert.True(dp[i, j]); }
[Fact] public void MatchForZeroOrMoreNoMatchDpRemainsFalse() { var inputString = "abc"; var pattern = "xyz*"; var dp = new bool[4,5]; int i = 3; int j = 4; Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, i, j); Assert.False(dp[i, j]); }

    }
}
