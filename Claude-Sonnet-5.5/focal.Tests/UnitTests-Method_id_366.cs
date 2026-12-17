using Xunit;

namespace focal.Tests
{
    public class Method_id_366Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDifferentLengthsThrowsArgumentException() { var s1 = "abc"; var s2 = "ab"; Assert.Throws<ArgumentException>(() => Method_id_366.Calculate(s1, s2)); }
[Fact] public void TestEmptyStringsReturnsZero() { var s1 = ""; var s2 = ""; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(0, result); }
[Fact] public void TestIdenticalStringsReturnsZero() { var s1 = "hello"; var s2 = "hello"; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(0, result); }
[Fact] public void TestCompletelyDifferentStringsReturnsLength() { var s1 = "abcd"; var s2 = "wxyz"; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(4, result); }
[Fact] public void TestPartiallyDifferentStringsReturnsCorrectDistance() { var s1 = "karolin"; var s2 = "kathrin"; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(3, result); }
[Fact] public void TestCaseSensitiveComparison() { var s1 = "Abc"; var s2 = "abc"; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(1, result); }
[Fact] public void TestSingleCharacterDifferent() { var s1 = "a"; var s2 = "b"; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(1, result); }

    }
}
