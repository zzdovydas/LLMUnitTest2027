using Xunit;

namespace focal.Tests
{
    public class Method_id_405Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestHammingDistanceDifferentLengthsThrowsException() { string a = "1010"; string b = "101"; Assert.Throws<Exception>(() => Method_id_405.HammingDistance(a, b)); }
[Fact] public void TestHammingDistanceIdenticalStringsReturnsZero() { string a = "101010"; string b = "101010"; var result = Method_id_405.HammingDistance(a, b); Assert.Equal(0, result); }
[Fact] public void TestHammingDistanceAllDifferentReturnsLength() { string a = "111"; string b = "000"; var result = Method_id_405.HammingDistance(a, b); Assert.Equal(3, result); }
[Fact] public void TestHammingDistanceSomeDifferencesReturnsCount() { string a = "1101"; string b = "1000"; var result = Method_id_405.HammingDistance(a, b); Assert.Equal(2, result); }
[Fact] public void TestHammingDistanceEmptyStringsReturnsZero() { string a = ""; string b = ""; var result = Method_id_405.HammingDistance(a, b); Assert.Equal(0, result); }

    }
}
