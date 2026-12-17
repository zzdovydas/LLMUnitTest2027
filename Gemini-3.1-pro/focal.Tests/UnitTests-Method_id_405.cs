using Xunit;

namespace focal.Tests
{
    public class Method_id_405Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIdenticalStringsReturnsZero() { string a = "abc"; string b = "abc"; Decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(0m, result); }
[Fact] public void TestDifferentStringsSameLengthReturnsCorrectDistance() { string a = "abcd"; string b = "abef"; Decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(2m, result); }
[Fact] public void TestDifferentLengthsThrowsException() { string a = "abc"; string b = "ab"; Assert.Throws<Exception>(() => Method_id_405.HammingDistance(a, b)); }
[Fact] public void TestEmptyStringsReturnsZero() { string a = ""; string b = ""; Decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(0m, result); }
[Fact] public void TestCompletelyDifferentStringsReturnsLength() { string a = "xyz"; string b = "abc"; Decimal result = Method_id_405.HammingDistance(a, b); Assert.Equal(3m, result); }

    }
}
