using Xunit;

namespace focal.Tests
{
    public class Method_id_366Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CalculateIdenticalStringsReturnsZero() { string s1 = "hello"; string s2 = "hello"; int result = Method_id_366.Calculate(s1, s2); Assert.Equal(0, result); }
[Fact] public void CalculateCompletelyDifferentStringsReturnsLength() { string s1 = "abc"; string s2 = "xyz"; int result = Method_id_366.Calculate(s1, s2); Assert.Equal(3, result); }
[Fact] public void CalculatePartiallyDifferentStringsReturnsExpectedDistance() { string s1 = "karolin"; string s2 = "kathrin"; int result = Method_id_366.Calculate(s1, s2); Assert.Equal(3, result); }
[Fact] public void CalculateDifferentLengthStringsThrowsArgumentException() { string s1 = "hello"; string s2 = "world!"; Assert.Throws<ArgumentException>(() => Method_id_366.Calculate(s1, s2)); }
[Fact] public void CalculateEmptyStringsReturnsZero() { string s1 = ""; string s2 = ""; int result = Method_id_366.Calculate(s1, s2); Assert.Equal(0, result); }

    }
}
