using Xunit;

namespace focal.Tests
{
    public class Method_id_405Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestDifferentLengthThrowsException() { var ex = Assert.Throws<Exception>(() => Method_id_405.HammingDistance("abc", "ab")); Assert.Equal("Cannot compute Hamming distance - strings have different length", ex.Message); }
[Fact] public void TestIdenticalStringsReturnsZero() { Decimal result = Method_id_405.HammingDistance("abcdef", "abcdef"); Assert.Equal(0m, result); }
[Fact] public void TestEmptyStringsReturnsZero() { Decimal result = Method_id_405.HammingDistance("", ""); Assert.Equal(0m, result); }
[Fact] public void TestCompletelyDifferentStringsReturnsLength() { Decimal result = Method_id_405.HammingDistance("abc", "xyz"); Assert.Equal(3m, result); }
[Fact] public void TestPartiallyDifferentStringsReturnsCount() { Decimal result = Method_id_405.HammingDistance("karolin", "kathrin"); Assert.Equal(3m, result); }
[Fact] public void TestCaseSensitiveDifferenceCounted() { Decimal result = Method_id_405.HammingDistance("Abc", "abc"); Assert.Equal(1m, result); }

    }
}
