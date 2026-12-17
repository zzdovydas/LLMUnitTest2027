using Xunit;

namespace focal.Tests
{
    public class Method_id_309Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestIsPerfectNumberWithPerfectNumberReturnsTrue() { int number = 6; bool result = Method_id_309.IsPerfectNumber(number); Assert.True(result); }
[Fact] public void TestIsPerfectNumberWithAnotherPerfectNumberReturnsTrue() { int number = 28; bool result = Method_id_309.IsPerfectNumber(number); Assert.True(result); }
[Fact] public void TestIsPerfectNumberWithNonPerfectNumberReturnsFalse() { int number = 10; bool result = Method_id_309.IsPerfectNumber(number); Assert.False(result); }
[Fact] public void TestIsPerfectNumberWithZeroReturnsTrue() { int number = 0; bool result = Method_id_309.IsPerfectNumber(number); Assert.True(result); }
[Fact] public void TestIsPerfectNumberWithOneReturnsFalse() { int number = 1; bool result = Method_id_309.IsPerfectNumber(number); Assert.False(result); }
[Fact] public void TestIsPerfectNumberWithNegativeNumberThrowsArgumentException() { int number = -5; Assert.Throws<ArgumentException>(() => Method_id_309.IsPerfectNumber(number)); }

    }
}
