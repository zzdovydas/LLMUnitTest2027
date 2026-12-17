using Xunit;

namespace focal.Tests
{
    public class Method_id_405Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDifferentLengthStringsThrowsException() { string a = "abc"; string b = "ab"; Assert.Throws<Exception>(() => Method_id_405.HammingDistance(a, b)); }
[Fact] public void TestEmptyStringsReturnsZero() { string a = ""; string b = ""; Decimal distance = Method_id_405.HammingDistance(a, b); Assert.Equal(0, distance); }
[Fact] public void TestIdenticalStringsReturnsZero() { string a = "abc"; string b = "abc"; Decimal distance = Method_id_405.HammingDistance(a, b); Assert.Equal(0, distance); }
[Fact] public void TestCompletelyDifferentStringsReturnsLength() { string a = "abc"; string b = "xyz"; Decimal distance = Method_id_405.HammingDistance(a, b); Assert.Equal(3, distance); }
[Fact] public void TestStringsWithSpecialCharactersReturnsCorrectDistance() { string a = "!@#$"; string b = "1234"; Decimal distance = Method_id_405.HammingDistance(a, b); Assert.Equal(4, distance); }

    }
}
