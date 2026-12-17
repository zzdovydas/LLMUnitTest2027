using Xunit;

namespace focal.Tests
{
    public class Method_id_309Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeNumberThrowsArgumentException() { Assert.Throws<ArgumentException>(() => Method_id_309.IsPerfectNumber(-1)); }
[Fact] public void TestZeroReturnsTrue() { var result = Method_id_309.IsPerfectNumber(0); Assert.True(result); }
[Fact] public void TestPerfectNumberReturnsTrue() { var result = Method_id_309.IsPerfectNumber(6); Assert.True(result); }
[Fact] public void TestNonPerfectNumberReturnsFalse() { var result = Method_id_309.IsPerfectNumber(5); Assert.False(result); }

    }
}
