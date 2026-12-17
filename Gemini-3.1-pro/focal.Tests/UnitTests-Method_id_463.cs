using Xunit;

namespace focal.Tests
{
    public class Method_id_463Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNumberLessThanTwoReturnsFalse() { int number = 1; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] public void TestNegativeNumberReturnsFalse() { int number = -5; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] public void TestNumberTwoReturnsTrue() { int number = 2; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] public void TestLargerPrimeNumberReturnsTrue() { int number = 17; bool result = Method_id_463.CheckNumber(number); Assert.True(result); }
[Fact] public void TestCompositeNumberReturnsFalse() { int number = 9; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }
[Fact] public void TestEvenCompositeNumberReturnsFalse() { int number = 4; bool result = Method_id_463.CheckNumber(number); Assert.False(result); }

    }
}
