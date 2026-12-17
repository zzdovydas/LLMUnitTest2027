using Xunit;

namespace focal.Tests
{
    public class Method_id_309Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeNumberThrowsArgumentException() { Assert.Throws<ArgumentException>(() => Method_id_309.IsPerfectNumber(-1)); }
[Theory] [InlineData(6)] [InlineData(28)] [InlineData(496)] [InlineData(8128)] public void TestPerfectNumbersReturnTrue(int number) { bool result = Method_id_309.IsPerfectNumber(number); Assert.True(result); }
[Theory] [InlineData(1)] [InlineData(2)] [InlineData(12)] [InlineData(27)] [InlineData(100)] public void TestNonPerfectNumbersReturnFalse(int number) { bool result = Method_id_309.IsPerfectNumber(number); Assert.False(result); }
[Fact] public void TestZeroReturnsTrue() { bool result = Method_id_309.IsPerfectNumber(0); Assert.True(result); }

    }
}
