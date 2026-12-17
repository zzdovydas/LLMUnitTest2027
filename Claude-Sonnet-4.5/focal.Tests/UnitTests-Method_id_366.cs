using Xunit;

namespace focal.Tests
{
    public class Method_id_366Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEqualLengthStringsWithNoDifferencesReturnsZero() { var s1 = "hello"; var s2 = "hello"; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(0, result); }
[Fact] internal void TestEqualLengthStringsWithOneDifferenceReturnsOne() { var s1 = "hello"; var s2 = "hallo"; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(1, result); }
[Fact] internal void TestEqualLengthStringsWithMultipleDifferencesReturnsCorrectCount() { var s1 = "abcde"; var s2 = "fghij"; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(5, result); }
[Fact] internal void TestDifferentLengthStringsThrowsArgumentException() { var s1 = "hello"; var s2 = "world!"; Assert.Throws<ArgumentException>(() => Method_id_366.Calculate(s1, s2)); }
[Fact] internal void TestEmptyStringsReturnsZero() { var s1 = ""; var s2 = ""; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(0, result); }
[Fact] internal void TestSingleCharacterStringsWithDifferenceReturnsOne() { var s1 = "a"; var s2 = "b"; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(1, result); }
[Fact] internal void TestSingleCharacterStringsWithNoDifferenceReturnsZero() { var s1 = "a"; var s2 = "a"; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(0, result); }
[Fact] internal void TestLongerStringsWithPartialDifferencesReturnsCorrectCount() { var s1 = "karolin"; var s2 = "kathrin"; var result = Method_id_366.Calculate(s1, s2); Assert.Equal(3, result); }
[Fact] internal void TestFirstStringLongerThrowsArgumentException() { var s1 = "longer"; var s2 = "short"; Assert.Throws<ArgumentException>(() => Method_id_366.Calculate(s1, s2)); }
[Fact] internal void TestSecondStringLongerThrowsArgumentException() { var s1 = "short"; var s2 = "longer"; Assert.Throws<ArgumentException>(() => Method_id_366.Calculate(s1, s2)); }

    }
}
