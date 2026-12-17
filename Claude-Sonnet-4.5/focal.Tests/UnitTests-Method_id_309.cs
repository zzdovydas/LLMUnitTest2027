using Xunit;

namespace focal.Tests
{
    public class Method_id_309Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNegativeNumberThrowsArgumentException() { var exception = Assert.Throws<ArgumentException>(() => Method_id_309.IsPerfectNumber(-1)); Assert.Contains("cannot be negative", exception.Message); }
[Fact] internal void TestZeroReturnsFalse() { var result = Method_id_309.IsPerfectNumber(0); Assert.False(result); }
[Fact] internal void TestOneReturnsFalse() { var result = Method_id_309.IsPerfectNumber(1); Assert.False(result); }
[Fact] internal void TestSixReturnsTrue() { var result = Method_id_309.IsPerfectNumber(6); Assert.True(result); }
[Fact] internal void TestTwentyEightReturnsTrue() { var result = Method_id_309.IsPerfectNumber(28); Assert.True(result); }
[Fact] internal void TestFourHundredNinetySixReturnsTrue() { var result = Method_id_309.IsPerfectNumber(496); Assert.True(result); }
[Fact] internal void TestTwoReturnsFalse() { var result = Method_id_309.IsPerfectNumber(2); Assert.False(result); }
[Fact] internal void TestFiveReturnsFalse() { var result = Method_id_309.IsPerfectNumber(5); Assert.False(result); }
[Fact] internal void TestTenReturnsFalse() { var result = Method_id_309.IsPerfectNumber(10); Assert.False(result); }
[Fact] internal void TestTwelveReturnsFalse() { var result = Method_id_309.IsPerfectNumber(12); Assert.False(result); }

    }
}
