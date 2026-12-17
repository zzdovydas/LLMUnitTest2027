using Xunit;

namespace focal.Tests
{
    public class Method_id_362Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MatchForZeroOrMoreWhenZeroOccurrencesMatchSetsCurrentTrue() { Arrange.String inputString = "x"; String pattern = "a*"; Int32 i = 1; Int32 j = 2; Boolean[,] dp = new Boolean[i + 1, j + 1]; dp[i, j - 2] = true; Act.Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, i, j); Assert.True(dp[i, j]); }
[Fact] public void MatchForZeroOrMoreWhenCharMatchesAndPreviousStateTrueSetsCurrentTrue() { Arrange.String inputString = "aa"; String pattern = "a*"; Int32 i = 2; Int32 j = 2; Boolean[,] dp = new Boolean[i + 1, j + 1]; dp[i, j - 2] = false; dp[i - 1, j] = true; Act.Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, i, j); Assert.True(dp[i, j]); }
[Fact] public void MatchForZeroOrMoreWhenCharMatchesButPreviousStateFalseSetsCurrentFalse() { Arrange.String inputString = "ba"; String pattern = "a*"; Int32 i = 2; Int32 j = 2; Boolean[,] dp = new Boolean[i + 1, j + 1]; dp[i, j - 2] = false; dp[i - 1, j] = false; Act.Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, i, j); Assert.False(dp[i, j]); }
[Fact] public void MatchForZeroOrMoreWhenWildcardMatchesAndPreviousStateTrueSetsCurrentTrue() { Arrange.String inputString = "a"; String pattern = ".*"; Int32 i = 1; Int32 j = 2; Boolean[,] dp = new Boolean[i + 1, j + 1]; dp[i, j - 2] = false; dp[i - 1, j] = true; Act.Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, i, j); Assert.True(dp[i, j]); }
[Fact] public void MatchForZeroOrMoreWhenWildcardMatchesButPreviousStateFalseSetsCurrentFalse() { Arrange.String inputString = "a"; String pattern = ".*"; Int32 i = 1; Int32 j = 2; Boolean[,] dp = new Boolean[i + 1, j + 1]; dp[i, j - 2] = false; dp[i - 1, j] = false; Act.Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, i, j); Assert.False(dp[i, j]); }
[Fact] public void MatchForZeroOrMoreWhenNoMatchAndNoPreviousStarMatchSetsCurrentFalse() { Arrange.String inputString = "b"; String pattern = "a*"; Int32 i = 1; Int32 j = 2; Boolean[,] dp = new Boolean[i + 1, j + 1]; dp[i, j - 2] = false; Act.Method_id_362.MatchForZeroOrMore(inputString, pattern, dp, i, j); Assert.False(dp[i, j]); }

    }
}
