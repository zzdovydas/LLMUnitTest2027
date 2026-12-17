using Xunit;

namespace focal.Tests
{
    public class Method_id_361Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MatchForZeroOrMoreSetsTrueWhenDpJMinusTwoIsTrue() { string inputString = "a"; string pattern = "x*"; bool[,] dp = new bool[2, 3]; int i = 1; int j = 2; dp[i, j - 2] = true; dp[i, j] = false; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, i, j); Xunit.Assert.True(dp[i, j]); }
[Fact] public void MatchForZeroOrMoreCopiesTrueValueWhenCharactersMatchAndDpJMinusTwoIsFalse() { string inputString = "a"; string pattern = "a*"; bool[,] dp = new bool[2, 3]; int i = 1; int j = 2; dp[i, j - 2] = false; dp[i - 1, j] = true; dp[i, j] = false; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, i, j); Xunit.Assert.True(dp[i, j]); }
[Fact] public void MatchForZeroOrMoreCopiesTrueValueWhenPatternIsDotAndDpJMinusTwoIsFalse() { string inputString = "a"; string pattern = ".*"; bool[,] dp = new bool[2, 3]; int i = 1; int j = 2; dp[i, j - 2] = false; dp[i - 1, j] = true; dp[i, j] = false; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, i, j); Xunit.Assert.True(dp[i, j]); }
[Fact] public void MatchForZeroOrMoreKeepsFalseWhenNoMatchAndDpJMinusTwoIsFalse() { string inputString = "a"; string pattern = "b*"; bool[,] dp = new bool[2, 3]; int i = 1; int j = 2; dp[i, j - 2] = false; dp[i - 1, j] = true; dp[i, j] = false; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, i, j); Xunit.Assert.False(dp[i, j]); }
[Fact] public void MatchForZeroOrMoreCopiesFalseValueWhenCharactersMatchAndDpJMinusTwoIsFalse() { string inputString = "a"; string pattern = "a*"; bool[,] dp = new bool[2, 3]; int i = 1; int j = 2; dp[i, j - 2] = false; dp[i - 1, j] = false; dp[i, j] = true; Method_id_361.MatchForZeroOrMore(inputString, pattern, dp, i, j); Xunit.Assert.False(dp[i, j]); }

    }
}
