using Xunit;

namespace focal.Tests
{
    public class Method_id_438Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPrimeNumberReturnsTrue() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(7); Assert.True(result); }
[Fact] public void TestCompositeNumberReturnsFalse() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(9); Assert.False(result); }
[Fact] public void TestEvenNumberReturnsFalse() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(4); Assert.False(result); }
[Fact] public void TestTwoReturnsTrue() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(2); Assert.True(result); }
[Fact] public void TestOneReturnsTrue() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(1); Assert.True(result); }
[Fact] public void TestZeroReturnsTrue() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(0); Assert.True(result); }
[Fact] public void TestNegativeNumberReturnsTrue() { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(-5); Assert.True(result); }
[Theory] [InlineData(3, true)] [InlineData(5, true)] [InlineData(11, true)] [InlineData(15, false)] [InlineData(25, false)] [InlineData(97, true)] public void TestVariousNumbers(int number, bool expected) { var instance = new Method_id_438(); bool result = instance.CheckIfTheNumberIsPrime(number); Assert.Equal(expected, result); }

    }
}
