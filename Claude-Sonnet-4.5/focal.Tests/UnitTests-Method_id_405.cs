using Xunit;

namespace focal.Tests
{
    public class Method_id_405Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEqualLengthStringsWithNoDifferencesReturnsZero() { string a = "hello"; string b = "hello"; decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(0, result); }
[Fact] internal void TestEqualLengthStringsWithOneDifferenceReturnsOne() { string a = "hello"; string b = "hallo"; decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(1, result); }
[Fact] internal void TestEqualLengthStringsWithMultipleDifferencesReturnsCorrectCount() { string a = "karolin"; string b = "kathrin"; decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(3, result); }
[Fact] internal void TestEqualLengthStringsCompletelyDifferentReturnsLength() { string a = "abc"; string b = "xyz"; decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(3, result); }
[Fact] internal void TestDifferentLengthStringsThrowsException() { string a = "hello"; string b = "world!"; Assert.Throws<Exception>(() => Method_id_405.HammingDistance(a, b)); }
[Fact] internal void TestFirstStringLongerThanSecondThrowsException() { string a = "longer"; string b = "short"; Assert.Throws<Exception>(() => Method_id_405.HammingDistance(a, b)); }
[Fact] internal void TestSecondStringLongerThanFirstThrowsException() { string a = "short"; string b = "longer"; Assert.Throws<Exception>(() => Method_id_405.HammingDistance(a, b)); }
[Fact] internal void TestEmptyStringsReturnsZero() { string a = ""; string b = ""; decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(0, result); }
[Fact] internal void TestSingleCharacterSameReturnsZero() { string a = "a"; string b = "a"; decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(0, result); }
[Fact] internal void TestSingleCharacterDifferentReturnsOne() { string a = "a"; string b = "b"; decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(1, result); }
[Fact] internal void TestStringsWithSpecialCharacters() { string a = "a@#$"; string b = "b@#$"; decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(1, result); }
[Fact] internal void TestStringsWithNumbers() { string a = "12345"; string b = "12346"; decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(1, result); }
[Fact] internal void TestCaseSensitiveComparison() { string a = "Hello"; string b = "hello"; decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(1, result); }

    }
}
