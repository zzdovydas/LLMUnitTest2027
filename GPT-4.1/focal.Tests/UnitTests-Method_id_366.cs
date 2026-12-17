using Xunit;

namespace focal.Tests
{
    public class Method_id_366Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestCalculateWithUnequalLengthThrowsArgumentException() { string s1 = "abc"; string s2 = "abcd"; Assert.Throws<ArgumentException>(() => Method_id_366.Calculate(s1, s2)); }
[Fact] public void TestCalculateWithEmptyStringsReturnsZero() { string s1 = string.Empty; string s2 = string.Empty; int result = Method_id_366.Calculate(s1, s2); Assert.Equal(0, result); }
[Fact] public void TestCalculateWithIdenticalStringsReturnsZero() { string s1 = "test"; string s2 = "test"; int result = Method_id_366.Calculate(s1, s2); Assert.Equal(0, result); }
[Fact] public void TestCalculateWithOneDifferenceReturnsOne() { string s1 = "test"; string s2 = "tent"; int result = Method_id_366.Calculate(s1, s2); Assert.Equal(1, result); }
[Fact] public void TestCalculateWithAllDifferentReturnsCount() { string s1 = "abcd"; string s2 = "wxyz"; int result = Method_id_366.Calculate(s1, s2); Assert.Equal(4, result); }

    }
}
