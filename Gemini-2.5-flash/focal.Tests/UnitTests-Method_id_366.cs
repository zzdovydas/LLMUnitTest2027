using Xunit;

namespace focal.Tests
{
    public class Method_id_366Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateReturnsZeroForIdenticalStrings() { string s1 = "abc"; string s2 = "abc"; int expected = 0; int actual = Method_id_366.Calculate(s1, s2); Assert.Equal(expected, actual); }
[Fact] public void CalculateReturnsCorrectDistanceForDifferentStrings() { string s1 = "karolin"; string s2 = "kathrin"; int expected = 3; int actual = Method_id_366.Calculate(s1, s2); Assert.Equal(expected, actual); }
[Fact] public void CalculateReturnsLengthForCompletelyDifferentStrings() { string s1 = "abc"; string s2 = "xyz"; int expected = 3; int actual = Method_id_366.Calculate(s1, s2); Assert.Equal(expected, actual); }
[Fact] public void CalculateReturnsZeroForEmptyStrings() { string s1 = ""; string s2 = ""; int expected = 0; int actual = Method_id_366.Calculate(s1, s2); Assert.Equal(expected, actual); }
[Fact] public void CalculateReturnsCorrectDistanceForStringsWithMixedCharacters() { string s1 = "abc123!"; string s2 = "axc453#"; int expected = 4; int actual = Method_id_366.Calculate(s1, s2); Assert.Equal(expected, actual); }
[Fact] public void CalculateThrowsArgumentExceptionForDifferentLengthStrings() { string s1 = "abc"; string s2 = "abcd"; Assert.Throws<ArgumentException>(() => Method_id_366.Calculate(s1, s2)); }

    }
}
