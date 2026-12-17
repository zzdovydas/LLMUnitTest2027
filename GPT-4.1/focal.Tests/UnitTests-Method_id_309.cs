using Xunit;

namespace focal.Tests
{
    public class Method_id_309Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeNumberThrowsArgumentException() { Assert.Throws<ArgumentException>(() => Method_id_309.IsPerfectNumber(-1)); }
[Fact] public void TestZeroReturnsFalse() { var result = Method_id_309.IsPerfectNumber(0); Assert.False(result); }
[Theory] [InlineData(6)] [InlineData(28)] [InlineData(496)] [InlineData(8128)] public void TestPerfectNumbersReturnTrue(int perfect) { var result = Method_id_309.IsPerfectNumber(perfect); Assert.True(result); }
[Theory] [InlineData(1)] [InlineData(2)] [InlineData(3)] [InlineData(10)] [InlineData(100)] public void TestNonPerfectNumbersReturnFalse(int notPerfect) { var result = Method_id_309.IsPerfectNumber(notPerfect); Assert.False(result); }

    }
}
